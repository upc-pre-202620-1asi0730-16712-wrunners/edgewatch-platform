using EdgeWatchPlatform.API.Reporting.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Reporting.Domain.Model.Queries;

namespace EdgeWatchPlatform.API.Reporting.Application.QueryServices;

public interface IGeneratedReportQueryService
{
    Task<IEnumerable<GeneratedReport>> Handle(GetAllGeneratedReportsByOrganizationIdQuery query, CancellationToken cancellationToken = default);
    Task<GeneratedReport?> Handle(GetGeneratedReportByIdQuery query, CancellationToken cancellationToken = default);

    /// <summary>QUALITY_CERTIFICATE reports of the recuperations of a component, or null when the component is not visible to the organization (US41).</summary>
    Task<IEnumerable<GeneratedReport>?> Handle(GetQualityCertificatesByComponentIdQuery query, CancellationToken cancellationToken = default);
}
