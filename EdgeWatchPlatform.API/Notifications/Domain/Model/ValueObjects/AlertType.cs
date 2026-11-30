namespace EdgeWatchPlatform.API.Notifications.Domain.Model.ValueObjects;

/// <summary>Business event that produced the alert (PARAMETER_DEVIATION, CRITICAL_FAULT, RECURRING_PATTERN, PREMATURE_FAILURE).</summary>
public enum AlertType { ParameterDeviation, CriticalFault, RecurringPattern, PrematureFailure }
