using System.Net.Mime;
using EdgeWatchPlatform.API.Shared.Interfaces.ASP.Configuration;
using EdgeWatchPlatform.API.Shared.Interfaces.ASP.Localization;
using EdgeWatchPlatform.API.Traceability.Application.Internal.OutboundServices.Acl;
using EdgeWatchPlatform.API.Traceability.Application.Services;
using EdgeWatchPlatform.API.Traceability.Domain.Model.Queries;
using EdgeWatchPlatform.API.Traceability.Interfaces.REST.Resources;
using EdgeWatchPlatform.API.Traceability.Interfaces.REST.Transform;
using EdgeWatchPlatform.API.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using IamUser = EdgeWatchPlatform.API.Iam.Domain.Model.Aggregates.User;

namespace EdgeWatchPlatform.API.Traceability.Interfaces.REST;

/// <summary>Recovered component endpoints.</summary>
[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Components")]
public class ComponentsController(
    IRecoveredComponentCommandService commandService,
    IRecoveredComponentQueryService queryService,
    ICustomerQueryService customerQueryService,
    ExternalIamService externalIamService,
    IStringLocalizer<SharedResource> localizer) : ControllerBase
{
    /// <summary>Registers a component of a customer. It starts in RECEIVED status.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(ComponentResource), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> RegisterComponent([FromBody] RegisterComponentResource resource, CancellationToken cancellationToken)
    {
        var command = RegisterComponentCommandFromResourceAssembler.ToCommandFromResource(resource);
        var result = await commandService.Handle(command, cancellationToken);
        return ActionResultFromRegisterComponentResultAssembler.ToActionResult(result, localizer, Request);
    }

    /// <summary>
    ///     Lists the components visible to the signed-in user's organization: a supplier sees the components of its customers;
    ///     an asset owner sees, in one consolidated view, the components of every customer linked to it with their supplier (US39).
    /// </summary>
    [HttpGet]
    [EndpointSummary("Get the components visible to the signed-in user's organization")]
    [ProducesResponseType(typeof(IEnumerable<ComponentResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllComponents(CancellationToken cancellationToken)
    {
        var organizationId = ((IamUser)HttpContext.Items["User"]!).OrganizationId;
        var asAssetOwner = await externalIamService.IsAssetOwner(organizationId, cancellationToken);
        var customers = asAssetOwner
            ? await customerQueryService.Handle(new GetAllCustomersByLinkedAssetOwnerOrganizationIdQuery(organizationId), cancellationToken)
            : await customerQueryService.Handle(new GetAllCustomersBySupplierOrganizationIdQuery(organizationId), cancellationToken);
        var customersById = customers.ToDictionary(c => c.Id);
        var components = asAssetOwner
            ? await queryService.Handle(new GetAllComponentsByAssetOwnerOrganizationIdQuery(organizationId), cancellationToken)
            : await queryService.Handle(new GetAllComponentsBySupplierOrganizationIdQuery(organizationId), cancellationToken);
        return Ok(components.Select(c => ComponentResourceFromEntityAssembler.ToResourceFromEntity(c, customersById.GetValueOrDefault(c.CustomerId))));
    }

    /// <summary>Gets a component by id. Components of other organizations are reported as not found.</summary>
    [HttpGet("{id:int}", Name = "GetComponentById")]
    [ProducesResponseType(typeof(ComponentResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetComponentById(int id, CancellationToken cancellationToken)
    {
        var organizationId = ((IamUser)HttpContext.Items["User"]!).OrganizationId;
        var component = await queryService.Handle(new GetComponentByIdQuery(id), cancellationToken);
        var customer = component is null ? null : await customerQueryService.Handle(new GetCustomerByIdQuery(component.CustomerId), cancellationToken);
        if (component is null || customer is null || (customer.SupplierOrganizationId != organizationId && customer.LinkedAssetOwnerOrganizationId != organizationId))
            return LocalizedProblemDetails.Create(localizer, StatusCodes.Status404NotFound, "NotFoundTitle", "ComponentNotFound", Request.Path);
        return Ok(ComponentResourceFromEntityAssembler.ToResourceFromEntity(component, customer));
    }

    /// <summary>Updates the editable data and status of a component.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ComponentResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateComponent(int id, [FromBody] UpdateComponentResource resource, CancellationToken cancellationToken)
    {
        var command = UpdateComponentCommandFromResourceAssembler.ToCommandFromResource(id, resource);
        var result = await commandService.Handle(command, cancellationToken);
        return ActionResultFromUpdateComponentResultAssembler.ToActionResult(result, localizer, Request);
    }
}
