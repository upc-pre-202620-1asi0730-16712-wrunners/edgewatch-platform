namespace EdgeWatchPlatform.API.Reporting.Domain.Model.ValueObjects;

/// <summary>One row of the PCR compliance report (US42, TS16).</summary>
public record PcrComplianceEntry(string GroupKey, string GroupLabel, int TotalReturned, int AchievedPcr, int PrematureFailures, int NotEvaluable,
    decimal ComplianceRate, decimal AverageServiceLifeHours);
