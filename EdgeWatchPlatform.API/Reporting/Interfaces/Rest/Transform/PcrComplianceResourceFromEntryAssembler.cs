using EdgeWatchPlatform.API.Reporting.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Reporting.Interfaces.Rest.Resources;

namespace EdgeWatchPlatform.API.Reporting.Interfaces.Rest.Transform;

public static class PcrComplianceResourceFromEntryAssembler
{
    public static PcrComplianceResource ToResourceFromEntry(PcrComplianceEntry e) =>
        new(e.GroupKey, e.GroupLabel, e.TotalReturned, e.AchievedPcr, e.PrematureFailures, e.NotEvaluable, e.ComplianceRate, e.AverageServiceLifeHours);
}
