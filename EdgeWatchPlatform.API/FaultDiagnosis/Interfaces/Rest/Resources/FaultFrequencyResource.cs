namespace EdgeWatchPlatform.API.FaultDiagnosis.Interfaces.Rest.Resources;

public record FaultFrequencyResource(int HvofSystemId, string Parameter, string Band, int Cases, int OpenCases, int RecurringCases, long FirstEpochMillis, long LastEpochMillis);
