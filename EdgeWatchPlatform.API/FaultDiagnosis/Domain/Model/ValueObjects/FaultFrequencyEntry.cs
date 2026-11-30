namespace EdgeWatchPlatform.API.FaultDiagnosis.Domain.Model.ValueObjects;

/// <summary>One row of the fault frequency report (US38): cases of a parameter and band on an HVOF system within a period.</summary>
public record FaultFrequencyEntry(int HvofSystemId, string Parameter, FaultBand Band, int Cases, int OpenCases, int RecurringCases, long FirstEpochMillis, long LastEpochMillis);
