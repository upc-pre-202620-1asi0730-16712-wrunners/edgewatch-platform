namespace EdgeWatchPlatform.API.Notifications.Domain.Model.ValueObjects;

/// <summary>Outcome of the e-mail channel for an alert (NOT_REQUESTED, SENT, FAILED, NOT_CONFIGURED).</summary>
public enum EmailDeliveryStatus { NotRequested, Sent, Failed, NotConfigured }
