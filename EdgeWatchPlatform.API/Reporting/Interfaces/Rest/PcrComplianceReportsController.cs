using System.Net.Mime;
using EdgeWatchPlatform.API.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using EdgeWatchPlatform.API.Reporting.Application.QueryServices;
using EdgeWatchPlatform.API.Reporting.Domain.Model.Queries;
using EdgeWatchPlatform.API.Reporting.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Reporting.Interfaces.Rest.Resources;
using EdgeWatchPlatform.API.Reporting.Interfaces.Rest.Transform;
using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using Microsoft.AspNetCore.Mvc;
using IamUser = EdgeWatchPlatform.API.Iam.Domain.Model.Aggregates.User;

namespace EdgeWatchPlatform.API.Reporting.Interfaces.Rest;

/// <summary>PCR compliance report (US42, TS16): the field returns visible to the organization grouped by supplier, machine model or component type.</summary>
[Authorize]
[ApiController]
[Route("api/v1/reports/pcr-compliance")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Reports")]
public class PcrComplianceReportsController(IPcrComplianceQueryService queryService) : ControllerBase
{
    /// <summary>Compliance rate per group. <c>groupBy</c>: SUPPLIER (default), MACHINE_MODEL or COMPONENT_TYPE; <c>from</c>/<c>to</c>: return dates (optional).</summary>
    [HttpGet]
    [EndpointSummary("Get the PCR compliance report")]
    [ProducesResponseType(typeof(IEnumerable<PcrComplianceResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPcrCompliance([FromQuery] string? groupBy, [FromQuery] DateOnly? from, [FromQuery] DateOnly? to, CancellationToken cancellationToken)
    {
        var organizationId = ((IamUser)HttpContext.Items["User"]!).OrganizationId;
        var grouping = groupBy.IsValidEnum<PcrComplianceGrouping>() ? groupBy!.ToEnum<PcrComplianceGrouping>() : PcrComplianceGrouping.Supplier;
        var entries = await queryService.Handle(new GetPcrComplianceByOrganizationIdQuery(organizationId, grouping, from, to), cancellationToken);
        return Ok(entries.Select(PcrComplianceResourceFromEntryAssembler.ToResourceFromEntry));
    }
}
