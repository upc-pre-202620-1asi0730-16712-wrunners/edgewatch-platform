using System.Net.Mime;
using EdgeWatchPlatform.API.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using EdgeWatchPlatform.API.Shared.Interfaces.ASP.Configuration;
using EdgeWatchPlatform.API.Shared.Interfaces.ASP.Localization;
using EdgeWatchPlatform.API.Traceability.Application.Services;
using EdgeWatchPlatform.API.Traceability.Domain.Model.Queries;
using EdgeWatchPlatform.API.Traceability.Interfaces.REST.Resources;
using EdgeWatchPlatform.API.Traceability.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using IamUser = EdgeWatchPlatform.API.Iam.Domain.Model.Aggregates.User;

namespace EdgeWatchPlatform.API.Traceability.Interfaces.REST;

/// <summary>Returns of a component from the field (nested resource, US40 / TS15) and its full history (US17).</summary>
[Authorize]
[ApiController]
[Route("api/v1/components/{componentId:int}")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Components")]
public class ComponentFieldReturnsController(
    IFieldReturnCommandService fieldReturnCommandService,
    IFieldReturnQueryService fieldReturnQueryService,
    IRecoveredComponentQueryService componentQueryService,
    IRecuperationQueryService recuperationQueryService,
    ICustomerQueryService customerQueryService,
    IStringLocalizer<SharedResource> localizer) : ControllerBase
{
    /// <summary>Registers the return of a delivered (IN_SERVICE) component with the hourmeter reached and the reason; the PCR outcome is evaluated.</summary>
    [HttpPost("field-returns")]
    [EndpointSummary("Register the return of a component from the field")]
    [ProducesResponseType(typeof(FieldReturnResource), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> RegisterFieldReturn(int componentId, [FromBody] RegisterFieldReturnResource resource, CancellationToken cancellationToken)
    {
        var user = (IamUser)HttpContext.Items["User"]!;
        var command = RegisterFieldReturnCommandFromResourceAssembler.ToCommandFromResource(componentId, user.Id, user.OrganizationId, resource);
        var result = await fieldReturnCommandService.Handle(command, cancellationToken);
        return ActionResultFromRegisterFieldReturnResultAssembler.ToActionResult(result, localizer, Request);
    }

    /// <summary>Lists the field returns of a component, newest first.</summary>
    [HttpGet("field-returns")]
    [EndpointSummary("Get the field returns of a component")]
    [ProducesResponseType(typeof(IEnumerable<FieldReturnResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllFieldReturnsByComponentId(int componentId, CancellationToken cancellationToken)
    {
        if (await VisibleComponent(componentId, cancellationToken) is null)
            return LocalizedProblemDetails.Create(localizer, StatusCodes.Status404NotFound, "NotFoundTitle", "ComponentNotFound", Request.Path);
        var fieldReturns = await fieldReturnQueryService.Handle(new GetAllFieldReturnsByComponentIdQuery(componentId), cancellationToken);
        return Ok(fieldReturns.Select(FieldReturnResourceFromEntityAssembler.ToResourceFromEntity));
    }

    /// <summary>Full history of a component: recuperations (with their linked spray sessions) and field returns.</summary>
    [HttpGet("history")]
    [EndpointSummary("Get the history of a component")]
    [ProducesResponseType(typeof(ComponentHistoryResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetComponentHistory(int componentId, CancellationToken cancellationToken)
    {
        var visible = await VisibleComponent(componentId, cancellationToken);
        if (visible is null) return LocalizedProblemDetails.Create(localizer, StatusCodes.Status404NotFound, "NotFoundTitle", "ComponentNotFound", Request.Path);
        var (component, customer) = visible.Value;
        var recuperations = await recuperationQueryService.Handle(new GetAllRecuperationsByComponentIdQuery(componentId), cancellationToken);
        var fieldReturns = await fieldReturnQueryService.Handle(new GetAllFieldReturnsByComponentIdQuery(componentId), cancellationToken);
        return Ok(new ComponentHistoryResource(ComponentResourceFromEntityAssembler.ToResourceFromEntity(component, customer),
            recuperations.Select(RecuperationResourceFromEntityAssembler.ToResourceFromEntity),
            fieldReturns.Select(FieldReturnResourceFromEntityAssembler.ToResourceFromEntity)));
    }

    /// <summary>The component and its customer when the signed-in organization is the supplier or the linked asset owner; null otherwise.</summary>
    private async Task<(Domain.Model.Aggregates.RecoveredComponent Component, Domain.Model.Aggregates.Customer Customer)?> VisibleComponent(int componentId, CancellationToken cancellationToken)
    {
        var organizationId = ((IamUser)HttpContext.Items["User"]!).OrganizationId;
        var component = await componentQueryService.Handle(new GetComponentByIdQuery(componentId), cancellationToken);
        if (component is null) return null;
        var customer = await customerQueryService.Handle(new GetCustomerByIdQuery(component.CustomerId), cancellationToken);
        if (customer is null || (customer.SupplierOrganizationId != organizationId && customer.LinkedAssetOwnerOrganizationId != organizationId)) return null;
        return (component, customer);
    }
}
