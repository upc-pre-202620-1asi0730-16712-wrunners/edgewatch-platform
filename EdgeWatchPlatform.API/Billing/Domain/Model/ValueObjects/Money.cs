namespace EdgeWatchPlatform.API.Billing.Domain.Model.ValueObjects;

/// <summary>A monetary amount with its ISO 4217 currency code.</summary>
public record Money(decimal Amount, string Currency);
