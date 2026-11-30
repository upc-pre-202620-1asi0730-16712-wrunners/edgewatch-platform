using System.Net.Mime;
using EdgeWatchPlatform.API.Equipment.Application.Services;
using EdgeWatchPlatform.API.Equipment.Domain.Model.Commands;
using EdgeWatchPlatform.API.Equipment.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Equipment.Domain.Model.Queries;
using EdgeWatchPlatform.API.Equipment.Interfaces.REST.Resources;
using EdgeWatchPlatform.API.Equipment.Interfaces.REST.Transform;
using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using EdgeWatchPlatform.API.Shared.Interfaces.Rest.ProblemDetails;
using EdgeWatchPlatform.API.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using Microsoft.AspNetCore.Mvc;
using IamUser = EdgeWatchPlatform.API.Iam.Domain.Model.Aggregates.User;

namespace EdgeWatchPlatform.API.Equipment.Interfaces.REST;

/// <summary>HVOF system endpoints.</summary>
[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("HVOF Systems")]
public class HvofSystemsController(
    IHvofSystemCommandService commandService,
    IHvofSystemQueryService queryService,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    /// <summary>Registers an HVOF system for an organization.</summary>
    [HttpPost]
    [EndpointSummary("Register an HVOF system")]
    [ProducesResponseType(typeof(HvofSystemResource), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RegisterHvofSystem([FromBody] RegisterHvofSystemResource resource, CancellationToken cancellationToken)
    {
        var command = RegisterHvofSystemCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await commandService.Handle(command, cancellationToken);
        return EquipmentActionResultAssembler.ToActionResultFromRegisterHvofSystemResult(this, result, problemDetailsFactory,
            system => CreatedAtRoute("GetHvofSystemById", new { id = system.Id }, HvofSystemResourceFromEntityAssembler.ToResourceFromEntity(system)),
            resource.Code);
    }

    /// <summary>Gets an HVOF system by id.</summary>
    [HttpGet("{id:int}", Name = "GetHvofSystemById")]
    [EndpointSummary("Get an HVOF system by id")]
    [ProducesResponseType(typeof(HvofSystemResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetHvofSystemById(int id, CancellationToken cancellationToken)
    {
        var system = await queryService.Handle(new GetHvofSystemByIdQuery(id), cancellationToken);
        return EquipmentActionResultAssembler.ToActionResultFromGetHvofSystemByIdResult(this, system, problemDetailsFactory,
            found => Ok(HvofSystemResourceFromEntityAssembler.ToResourceFromEntity(found)), id);
    }

    /// <summary>Updates the editable data of an HVOF system.</summary>
    [HttpPut("{id:int}")]
    [EndpointSummary("Update an HVOF system")]
    [ProducesResponseType(typeof(HvofSystemResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateHvofSystem(int id, [FromBody] UpdateHvofSystemResource resource, CancellationToken cancellationToken)
    {
        var result = await commandService.Handle(UpdateCommandsFromResourceAssembler.ToCommandFromResource(id, resource), cancellationToken);
        return EquipmentActionResultAssembler.ToActionResultFromResult(this, result, problemDetailsFactory,
            system => Ok(HvofSystemResourceFromEntityAssembler.ToResourceFromEntity(system)), id);
    }

    /// <summary>Changes the availability of an HVOF system (ACTIVE, MAINTENANCE, OUT_OF_SERVICE). Refused while a spray session is active on it.</summary>
    [HttpPatch("{id:int}/status")]
    [EndpointSummary("Change the status of an HVOF system")]
    [ProducesResponseType(typeof(HvofSystemResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ChangeHvofSystemStatus(int id, [FromBody] ChangeHvofSystemStatusResource resource, CancellationToken cancellationToken)
    {
        var result = await commandService.Handle(new ChangeHvofSystemStatusCommand(id, resource.Status.ToEnum<HvofSystemStatus>()), cancellationToken);
        return EquipmentActionResultAssembler.ToActionResultFromResult(this, result, problemDetailsFactory,
            system => Ok(HvofSystemResourceFromEntityAssembler.ToResourceFromEntity(system)), id);
    }

    /// <summary>Lists the HVOF systems of the signed-in user's organization.</summary>
    [HttpGet]
    [EndpointSummary("Get the HVOF systems of the signed-in user's organization")]
    [ProducesResponseType(typeof(IEnumerable<HvofSystemResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAllHvofSystems(CancellationToken cancellationToken)
    {
        var organizationId = ((IamUser)HttpContext.Items["User"]!).OrganizationId;
        var systems = await queryService.Handle(new GetAllHvofSystemsByOrganizationIdQuery(organizationId), cancellationToken);
        return Ok(systems.Select(HvofSystemResourceFromEntityAssembler.ToResourceFromEntity));
    }
}
