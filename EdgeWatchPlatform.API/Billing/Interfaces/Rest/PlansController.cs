using System.Net.Mime;
using EdgeWatchPlatform.API.Billing.Application.QueryServices;
using EdgeWatchPlatform.API.Billing.Domain.Model;
using EdgeWatchPlatform.API.Billing.Domain.Model.Errors;
using EdgeWatchPlatform.API.Billing.Domain.Model.Queries;
using EdgeWatchPlatform.API.Billing.Interfaces.Rest.Resources;
using EdgeWatchPlatform.API.Billing.Interfaces.Rest.Transform;
using EdgeWatchPlatform.API.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using EdgeWatchPlatform.API.Shared.Interfaces.Rest.ProblemDetails;
using Microsoft.AspNetCore.Mvc;

namespace EdgeWatchPlatform.API.Billing.Interfaces.Rest;

/// <summary>Catalog of commercial plans.</summary>
[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Plans")]
public class PlansController(IPlanQueryService queryService, ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    /// <summary>Lists every plan (OPERATOR plans for suppliers, ASSET_OWNER plans for asset owners).</summary>
    [HttpGet]
    [EndpointSummary("Get all plans")]
    [ProducesResponseType(typeof(IEnumerable<PlanResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllPlans(CancellationToken cancellationToken)
    {
        var plans = await queryService.Handle(new GetAllPlansQuery(), cancellationToken);
        return Ok(plans.Select(PlanResourceFromEntityAssembler.ToResourceFromEntity));
    }

    /// <summary>Gets a plan by id.</summary>
    [HttpGet("{id:int}", Name = "GetPlanById")]
    [EndpointSummary("Get a plan by id")]
    [ProducesResponseType(typeof(PlanResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPlanById(int id, CancellationToken cancellationToken)
    {
        var plan = await queryService.Handle(new GetPlanByIdQuery(id), cancellationToken);
        return plan is null
            ? BillingActionResultAssembler.ToActionResultFromError(this, BillingError.PlanNotFound, BillingErrors.PlanNotFound, problemDetailsFactory, id)
            : Ok(PlanResourceFromEntityAssembler.ToResourceFromEntity(plan));
    }
}
