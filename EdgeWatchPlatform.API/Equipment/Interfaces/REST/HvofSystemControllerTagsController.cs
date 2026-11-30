using System.Net.Mime;
using EdgeWatchPlatform.API.Equipment.Application.Services;
using EdgeWatchPlatform.API.Equipment.Domain.Model;
using EdgeWatchPlatform.API.Equipment.Domain.Model.Errors;
using EdgeWatchPlatform.API.Equipment.Domain.Model.Queries;
using EdgeWatchPlatform.API.Equipment.Interfaces.REST.Resources;
using EdgeWatchPlatform.API.Equipment.Interfaces.REST.Transform;
using EdgeWatchPlatform.API.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using EdgeWatchPlatform.API.Shared.Interfaces.Rest.ProblemDetails;
using Microsoft.AspNetCore.Mvc;

namespace EdgeWatchPlatform.API.Equipment.Interfaces.REST;

/// <summary>Tag file of a controller: import with proposed mapping, listing and confirmation of each mapping (nested resource).</summary>
[Authorize]
[ApiController]
[Route("api/v1/hvof-systems/{hvofSystemId:int}/controllers/{controllerId:int}")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("HVOF Systems")]
public class HvofSystemControllerTagsController(
    IHvofSystemCommandService commandService,
    IHvofSystemQueryService queryService,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    /// <summary>Imports the tags of the controller (rows parsed by the client from the CSV or JSON file) and proposes a mapping for each one.</summary>
    [HttpPost("tag-imports")]
    [EndpointSummary("Import the tag file of a controller")]
    [ProducesResponseType(typeof(IEnumerable<ControllerTagResource>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ImportControllerTags(int hvofSystemId, int controllerId, [FromBody] ImportControllerTagsResource resource,
        CancellationToken cancellationToken)
    {
        var command = ImportControllerTagsCommandFromResourceAssembler.ToCommandFromResource(hvofSystemId, controllerId, resource);
        var result = await commandService.Handle(command, cancellationToken);
        return EquipmentActionResultAssembler.ToActionResultFromResult(this, result, problemDetailsFactory,
            tags => Created($"/api/v1/hvof-systems/{hvofSystemId}/controllers/{controllerId}/tags", tags.Select(ControllerTagResourceFromEntityAssembler.ToResourceFromEntity)),
            result.Error is EquipmentError.HvofSystemNotFound ? (object)hvofSystemId : controllerId);
    }

    /// <summary>Lists the tags of the controller with their proposed or confirmed mapping.</summary>
    [HttpGet("tags")]
    [EndpointSummary("Get the tags of a controller")]
    [ProducesResponseType(typeof(IEnumerable<ControllerTagResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllTagsByControllerId(int hvofSystemId, int controllerId, CancellationToken cancellationToken)
    {
        var tags = await queryService.Handle(new GetAllTagsByControllerIdQuery(hvofSystemId, controllerId), cancellationToken);
        return tags is null
            ? EquipmentActionResultAssembler.ToActionResultFromError(this, EquipmentError.ControllerNotFound, EquipmentErrors.ControllerNotFound, problemDetailsFactory, controllerId)
            : Ok(tags.Select(ControllerTagResourceFromEntityAssembler.ToResourceFromEntity));
    }

    /// <summary>Confirms or corrects the mapping of a tag (role, subsystem and parameter).</summary>
    [HttpPut("tag-mappings/{tagId:int}")]
    [EndpointSummary("Confirm or correct the mapping of a tag")]
    [ProducesResponseType(typeof(ControllerTagResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> ConfirmControllerTagMapping(int hvofSystemId, int controllerId, int tagId,
        [FromBody] ConfirmControllerTagMappingResource resource, CancellationToken cancellationToken)
    {
        var command = ConfirmControllerTagMappingCommandFromResourceAssembler.ToCommandFromResource(hvofSystemId, controllerId, tagId, resource);
        var result = await commandService.Handle(command, cancellationToken);
        var detailArgument = result.Error switch
        {
            EquipmentError.HvofSystemNotFound => (object)hvofSystemId,
            EquipmentError.ControllerNotFound => controllerId,
            EquipmentError.DuplicateTagParameter => resource.Parameter ?? string.Empty,
            EquipmentError.SubsystemNotFound => resource.SubsystemId ?? 0,
            _ => tagId
        };
        return EquipmentActionResultAssembler.ToActionResultFromResult(this, result, problemDetailsFactory,
            tag => Ok(ControllerTagResourceFromEntityAssembler.ToResourceFromEntity(tag)), detailArgument);
    }
}
