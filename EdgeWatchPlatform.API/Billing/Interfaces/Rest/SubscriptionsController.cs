using System.Net.Mime;
using EdgeWatchPlatform.API.Billing.Application.CommandServices;
using EdgeWatchPlatform.API.Billing.Application.QueryServices;
using EdgeWatchPlatform.API.Billing.Domain.Model;
using EdgeWatchPlatform.API.Billing.Domain.Model.Commands;
using EdgeWatchPlatform.API.Billing.Domain.Model.Errors;
using EdgeWatchPlatform.API.Billing.Domain.Model.Queries;
using EdgeWatchPlatform.API.Billing.Interfaces.Rest.Resources;
using EdgeWatchPlatform.API.Billing.Interfaces.Rest.Transform;
using EdgeWatchPlatform.API.Iam.Domain.Model.Entities;
using EdgeWatchPlatform.API.Iam.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using EdgeWatchPlatform.API.Shared.Interfaces.Rest.ProblemDetails;
using Microsoft.AspNetCore.Mvc;
using IamUser = EdgeWatchPlatform.API.Iam.Domain.Model.Aggregates.User;

namespace EdgeWatchPlatform.API.Billing.Interfaces.Rest;

/// <summary>Subscriptions of the signed-in user's organization (the organization always comes from the token).</summary>
[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Subscriptions")]
public class SubscriptionsController(
    ISubscriptionCommandService commandService,
    ISubscriptionQueryService queryService,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    /// <summary>Subscribes the organization to a plan for one year starting today (ROLE_ORG_ADMIN). The previous active subscription is cancelled.</summary>
    [HttpPost]
    [EndpointSummary("Select a plan for the signed-in user's organization")]
    [ProducesResponseType(typeof(SubscriptionResource), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SelectPlan([FromBody] SelectPlanResource resource, CancellationToken cancellationToken)
    {
        var user = (IamUser)HttpContext.Items["User"]!;
        if (!user.HasRole(Role.ToIdFromName(Roles.RoleOrgAdmin)))
            return BillingActionResultAssembler.ToActionResultFromError(this, BillingError.Forbidden, BillingErrors.Forbidden, problemDetailsFactory);
        var result = await commandService.Handle(new SelectPlanCommand(user.OrganizationId, resource.PlanId), cancellationToken);
        return BillingActionResultAssembler.ToActionResultFromResult(this, result, problemDetailsFactory,
            subscription => CreatedAtRoute("GetSubscriptionById", new { id = subscription.Id }, SubscriptionResourceFromEntityAssembler.ToResourceFromEntity(subscription)),
            result.Error is BillingError.OrganizationNotFound ? (object)user.OrganizationId : resource.PlanId);
    }

    /// <summary>Lists the subscriptions of the organization, newest first (the ACTIVE one is the current subscription).</summary>
    [HttpGet]
    [EndpointSummary("Get the subscriptions of the signed-in user's organization")]
    [ProducesResponseType(typeof(IEnumerable<SubscriptionResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetAllSubscriptions(CancellationToken cancellationToken)
    {
        var organizationId = ((IamUser)HttpContext.Items["User"]!).OrganizationId;
        var subscriptions = await queryService.Handle(new GetAllSubscriptionsByOrganizationIdQuery(organizationId), cancellationToken);
        return Ok(subscriptions.Select(SubscriptionResourceFromEntityAssembler.ToResourceFromEntity));
    }

    /// <summary>Gets a subscription by id. Subscriptions of other organizations are reported as not found.</summary>
    [HttpGet("{id:int}", Name = "GetSubscriptionById")]
    [EndpointSummary("Get a subscription by id")]
    [ProducesResponseType(typeof(SubscriptionResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSubscriptionById(int id, CancellationToken cancellationToken)
    {
        var organizationId = ((IamUser)HttpContext.Items["User"]!).OrganizationId;
        var subscription = await queryService.Handle(new GetSubscriptionByIdQuery(id), cancellationToken);
        return subscription is null || subscription.OrganizationId != organizationId
            ? BillingActionResultAssembler.ToActionResultFromError(this, BillingError.SubscriptionNotFound, BillingErrors.SubscriptionNotFound, problemDetailsFactory, id)
            : Ok(SubscriptionResourceFromEntityAssembler.ToResourceFromEntity(subscription));
    }
}
