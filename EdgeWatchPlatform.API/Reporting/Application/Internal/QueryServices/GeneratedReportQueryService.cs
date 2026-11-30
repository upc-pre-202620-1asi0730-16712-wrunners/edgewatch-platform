using EdgeWatchPlatform.API.Reporting.Application.Internal.OutboundServices.Acl;
using EdgeWatchPlatform.API.Reporting.Application.QueryServices;
using EdgeWatchPlatform.API.Reporting.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Reporting.Domain.Model.Queries;
using EdgeWatchPlatform.API.Reporting.Domain.Repositories;

namespace EdgeWatchPlatform.API.Reporting.Application.Internal.QueryServices;

public class GeneratedReportQueryService(IGeneratedReportRepository reportRepository, ExternalTraceabilityService externalTraceabilityService) : IGeneratedReportQueryService
{
    public async Task<IEnumerable<GeneratedReport>> Handle(GetAllGeneratedReportsByOrganizationIdQuery query, CancellationToken cancellationToken = default) =>
        await reportRepository.FindByOrganizationIdAsync(query.OrganizationId, query.SubjectType, query.SubjectId, cancellationToken);

    public async Task<GeneratedReport?> Handle(GetGeneratedReportByIdQuery query, CancellationToken cancellationToken = default) =>
        await reportRepository.FindByIdAsync(query.GeneratedReportId, cancellationToken);

    public async Task<IEnumerable<GeneratedReport>?> Handle(GetQualityCertificatesByComponentIdQuery query, CancellationToken cancellationToken = default)
    {
        if (!await externalTraceabilityService.IsComponentVisibleToOrganization(query.ComponentId, query.OrganizationId, cancellationToken)) return null;
        var recuperationIds = await externalTraceabilityService.FetchRecuperationIdsByComponentId(query.ComponentId, cancellationToken);
        return recuperationIds.Count == 0 ? [] : await reportRepository.FindQualityCertificatesByRecuperationIdsAsync(recuperationIds, cancellationToken);
    }
}
