namespace EdgeWatchPlatform.API.Traceability.Domain.Model.ValueObjects;

/// <summary>Reference to the spray session that coated the component before it went to the field (owned by the field return).</summary>
public record OriginSession(int SessionId);
