using System.Net.Mime;
using EdgeWatchPlatform.API.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using EdgeWatchPlatform.API.Reporting.Application.QueryServices;
using EdgeWatchPlatform.API.Reporting.Domain.Model;
using EdgeWatchPlatform.API.Reporting.Domain.Model.Errors;
using EdgeWatchPlatform.API.Reporting.Domain.Model.Queries;
using EdgeWatchPlatform.API.Reporting.Interfaces.Rest.Resources;
using EdgeWatchPlatform.API.Reporting.Interfaces.Rest.Transform;
using EdgeWatchPlatform.API.Shared.Interfaces.Rest.ProblemDetails;
using Microsoft.AspNetCore.Mvc;
using IamUser = EdgeWatchPlatform.API.Iam.Domain.Model.Aggregates.User;

namespace EdgeWatchPlatform.API.Reporting.Interfaces.Rest;

/// <summary>Quality certificates issued for a component (nested resource, US41): visible to the supplier and to the linked asset owner.</summary>
[Authorize]
[ApiController]
[Route("api/v1/components/{componentId:int}/quality-certificates")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Components")]
public class ComponentQualityCertificatesController(IGeneratedReportQueryService queryService, ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    /// <summary>Lists the QUALITY_CERTIFICATE reports of every recuperation of the component, newest first; null when the component is not visible.</summary>
    [HttpGet]
    [EndpointSummary("Get the quality certificates of a component")]
    [ProducesResponseType(typeof(IEnumerable<GeneratedReportResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetQualityCertificatesByComponentId(int componentId, CancellationToken cancellationToken)
    {
        var organizationId = ((IamUser)HttpContext.Items["User"]!).OrganizationId;
        var certificates = await queryService.Handle(new GetQualityCertificatesByComponentIdQuery(componentId, organizationId), cancellationToken);
        return certificates is null
            ? ReportingActionResultAssembler.ToActionResultFromError(this, ReportingError.ComponentNotFound, ReportingErrors.ComponentNotFound, problemDetailsFactory, componentId)
            : Ok(certificates.Select(GeneratedReportResourceFromEntityAssembler.ToResourceFromEntity));
    }
}
