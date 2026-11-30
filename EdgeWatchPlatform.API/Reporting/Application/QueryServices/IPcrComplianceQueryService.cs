using EdgeWatchPlatform.API.Reporting.Domain.Model.Queries;
using EdgeWatchPlatform.API.Reporting.Domain.Model.ValueObjects;

namespace EdgeWatchPlatform.API.Reporting.Application.QueryServices;

public interface IPcrComplianceQueryService
{
    Task<IEnumerable<PcrComplianceEntry>> Handle(GetPcrComplianceByOrganizationIdQuery query, CancellationToken cancellationToken = default);
}
