namespace EdgeWatchPlatform.API.Reporting.Interfaces.Rest.Resources;

public record PcrComplianceResource(string GroupKey, string GroupLabel, int TotalReturned, int AchievedPcr, int PrematureFailures, int NotEvaluable,
    decimal ComplianceRate, decimal AverageServiceLifeHours);
