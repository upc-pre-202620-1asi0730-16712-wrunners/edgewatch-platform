using System.Net.Mime;
using EdgeWatchPlatform.API.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using EdgeWatchPlatform.API.Reporting.Application.CommandServices;
using EdgeWatchPlatform.API.Reporting.Domain.Model;
using EdgeWatchPlatform.API.Reporting.Domain.Model.Commands;
using EdgeWatchPlatform.API.Reporting.Interfaces.Rest.Resources;
using EdgeWatchPlatform.API.Reporting.Interfaces.Rest.Transform;
using EdgeWatchPlatform.API.Shared.Interfaces.Rest.ProblemDetails;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using IamUser = EdgeWatchPlatform.API.Iam.Domain.Model.Aggregates.User;

namespace EdgeWatchPlatform.API.Reporting.Interfaces.Rest;

/// <summary>Quality certificate of a recuperation (nested resource, US35 / TS14).</summary>
[Authorize]
[ApiController]
[Route("api/v1/recuperations/{recuperationId:int}/quality-certificate")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Recuperations")]
public class RecuperationQualityCertificatesController(IGeneratedReportCommandService commandService, ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    /// <summary>Issues the certificate: the recuperation must be COMPLETED or DELIVERED and every linked session ended without shutdown readings. Registers a QUALITY_CERTIFICATE report.</summary>
    [HttpPost]
    [EndpointSummary("Issue the quality certificate of a recuperation")]
    [ProducesResponseType(typeof(GeneratedReportResource), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> IssueQualityCertificate(int recuperationId, [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] IssueQualityCertificateResource? resource, CancellationToken cancellationToken)
    {
        var user = (IamUser)HttpContext.Items["User"]!;
        var result = await commandService.Handle(new IssueQualityCertificateCommand(recuperationId, user.OrganizationId, user.Id, resource?.ReportTemplateId), cancellationToken);
        return ReportingActionResultAssembler.ToActionResultFromResult(this, result, problemDetailsFactory,
            report => CreatedAtRoute("GetGeneratedReportById", new { id = report.Id }, GeneratedReportResourceFromEntityAssembler.ToResourceFromEntity(report)),
            result.Error is ReportingError.ReportTemplateNotFound ? (object)(resource?.ReportTemplateId ?? 0) : recuperationId);
    }
}
