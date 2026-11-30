namespace EdgeWatchPlatform.API.FaultDiagnosis.Infrastructure.Configuration;

/// <summary>Recurrence detection settings bound from the <c>FaultDiagnosis</c> section (US29).</summary>
public class FaultRecurrenceSettings
{
    /// <summary>Cases of the same parameter and band on the same system that make the pattern recurring (the new case included).</summary>
    public int RecurrenceThreshold { get; set; } = 3;

    /// <summary>Length of the window, in days, in which the cases are counted.</summary>
    public int RecurrencePeriodDays { get; set; } = 30;
}
