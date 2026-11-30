using EdgeWatchPlatform.API.Reporting.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Reporting.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Shared.Domain.Repositories;

namespace EdgeWatchPlatform.API.Reporting.Domain.Repositories;

public interface IGeneratedReportRepository : IBaseRepository<GeneratedReport>
{
    /// <summary>Reports of QUALITY_CERTIFICATE templates whose subject is one of the recuperations, newest first.</summary>
    Task<IEnumerable<GeneratedReport>> FindQualityCertificatesByRecuperationIdsAsync(IReadOnlyCollection<int> recuperationIds, CancellationToken cancellationToken = default);

    Task<IEnumerable<GeneratedReport>> FindByOrganizationIdAsync(int organizationId, ReportSubjectType? subjectType, int? subjectId, CancellationToken cancellationToken = default);
}
