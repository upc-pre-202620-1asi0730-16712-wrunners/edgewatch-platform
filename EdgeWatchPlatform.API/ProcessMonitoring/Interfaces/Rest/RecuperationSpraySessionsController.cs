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

/// <summary>Spray sessions of a recuperation (nested resource). The recuperation is resolved through the Traceability context facade.</summary>
[Authorize]
[ApiController]
[Route("api/v1/recuperations/{recuperationId:int}/spray-sessions")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Recuperations")]
public class RecuperationSpraySessionsController(
    ISpraySessionQueryService queryService,
    ExternalTraceabilityService externalTraceabilityService,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    /// <summary>Lists the spray sessions of a recuperation of the signed-in user's organization.</summary>
    [HttpGet]
    [EndpointSummary("Get the spray sessions of a recuperation")]
    [ProducesResponseType(typeof(IEnumerable<SpraySessionResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllSpraySessionsByRecuperationId(int recuperationId, CancellationToken cancellationToken)
    {
        var organizationId = ((IamUser)HttpContext.Items["User"]!).OrganizationId;
        var supplierOrganizationId = await externalTraceabilityService.FetchRecuperationSupplierOrganizationId(recuperationId, cancellationToken);
        if (supplierOrganizationId is null || supplierOrganizationId != organizationId)
            return ProcessMonitoringActionResultAssembler.ToActionResultFromError(this, ProcessMonitoringError.RecuperationNotFound, ProcessMonitoringErrors.RecuperationNotFound, problemDetailsFactory, recuperationId);
        var sessions = await queryService.Handle(new GetAllSpraySessionsByRecuperationIdQuery(recuperationId), cancellationToken);
        return Ok(sessions.Select(SpraySessionResourceFromEntityAssembler.ToResourceFromEntity));
    }
}
