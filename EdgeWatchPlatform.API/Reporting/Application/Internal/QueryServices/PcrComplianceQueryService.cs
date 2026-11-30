using EdgeWatchPlatform.API.Reporting.Application.Internal.OutboundServices.Acl;
using EdgeWatchPlatform.API.Reporting.Application.QueryServices;
using EdgeWatchPlatform.API.Reporting.Domain.Model.Queries;
using EdgeWatchPlatform.API.Reporting.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Traceability.Interfaces.Acl;

namespace EdgeWatchPlatform.API.Reporting.Application.Internal.QueryServices;

/// <summary>US42 / TS16: compliance rate of the PCR grouped by supplier, machine model or component type.</summary>
public class PcrComplianceQueryService(ExternalTraceabilityService externalTraceabilityService, ExternalIamService externalIamService) : IPcrComplianceQueryService
{
    public async Task<IEnumerable<PcrComplianceEntry>> Handle(GetPcrComplianceByOrganizationIdQuery query, CancellationToken cancellationToken = default)
    {
        var returns = await externalTraceabilityService.FetchFieldReturns(query.OrganizationId, query.From, query.To, cancellationToken);
        var groups = returns.GroupBy(r => KeyOf(r, query.GroupBy)).OrderBy(g => g.Key);
        var entries = new List<PcrComplianceEntry>();
        foreach (var group in groups)
        {
            var items = group.ToList();
            var achieved = items.Count(r => r.Outcome == "ACHIEVED");
            var premature = items.Count(r => r.Outcome == "PREMATURE_FAILURE");
            var notEvaluable = items.Count - achieved - premature;
            var evaluable = achieved + premature;
            var label = query.GroupBy == PcrComplianceGrouping.Supplier ? await externalIamService.FetchOrganizationName(items[0].SupplierOrganizationId, cancellationToken) : group.Key;
            entries.Add(new PcrComplianceEntry(group.Key, string.IsNullOrEmpty(label) ? group.Key : label, items.Count, achieved, premature, notEvaluable,
                evaluable == 0 ? 0m : Math.Round((decimal)achieved / evaluable, 4), items.Count == 0 ? 0m : Math.Round((decimal)items.Average(r => r.ServiceLifeHours), 1)));
        }
        return entries;
    }

    private static string KeyOf(FieldReturnSnapshot r, PcrComplianceGrouping groupBy) => groupBy switch
    {
        PcrComplianceGrouping.Supplier => r.SupplierOrganizationId.ToString(),
        PcrComplianceGrouping.MachineModel => r.MachineModel,
        _ => r.ComponentType
    };
}
