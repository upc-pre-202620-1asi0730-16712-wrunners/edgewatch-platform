using System.Net.Mime;
using EdgeWatchPlatform.API.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using EdgeWatchPlatform.API.ProcessMonitoring.Application.Internal.OutboundServices.Acl;
using EdgeWatchPlatform.API.ProcessMonitoring.Application.QueryServices;
using EdgeWatchPlatform.API.ProcessMonitoring.Domain.Model;
using EdgeWatchPlatform.API.ProcessMonitoring.Domain.Model.Errors;
using EdgeWatchPlatform.API.ProcessMonitoring.Domain.Model.Queries;
using EdgeWatchPlatform.API.ProcessMonitoring.Interfaces.Rest.Resources;
using EdgeWatchPlatform.API.ProcessMonitoring.Interfaces.Rest.Transform;
using EdgeWatchPlatform.API.Shared.Interfaces.Rest.ProblemDetails;
using Microsoft.AspNetCore.Mvc;
using IamUser = EdgeWatchPlatform.API.Iam.Domain.Model.Aggregates.User;

namespace EdgeWatchPlatform.API.ProcessMonitoring.Interfaces.Rest;

/// <summary>Spray sessions of an HVOF system (nested resource, US24): history filtered by period.</summary>
[Authorize]
[ApiController]
[Route("api/v1/hvof-systems/{hvofSystemId:int}/spray-sessions")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("HVOF Systems")]
public class HvofSystemSpraySessionsController(
    ISpraySessionQueryService queryService,
    ExternalEquipmentService externalEquipmentService,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    /// <summary>Lists the sessions of the system started between <c>from</c> and <c>to</c> (ISO 8601, both optional), newest first. 404 when the system is not of the organization.</summary>
    [HttpGet]
    [EndpointSummary("Get the spray sessions of an HVOF system")]
    [ProducesResponseType(typeof(IEnumerable<SpraySessionResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllSpraySessionsByHvofSystemId(int hvofSystemId, [FromQuery] DateTimeOffset? from, [FromQuery] DateTimeOffset? to,
        CancellationToken cancellationToken)
    {
        var organizationId = ((IamUser)HttpContext.Items["User"]!).OrganizationId;
        var systemOrganizationId = await externalEquipmentService.FetchHvofSystemOrganizationId(hvofSystemId, cancellationToken);
        if (systemOrganizationId != organizationId)
            return ProcessMonitoringActionResultAssembler.ToActionResultFromError(this, ProcessMonitoringError.HvofSystemNotFound, ProcessMonitoringErrors.HvofSystemNotFound, problemDetailsFactory, hvofSystemId);
        var sessions = await queryService.Handle(new GetAllSpraySessionsByHvofSystemIdQuery(hvofSystemId, from, to), cancellationToken);
        return Ok(sessions.Select(SpraySessionResourceFromEntityAssembler.ToResourceFromEntity));
    }
}
