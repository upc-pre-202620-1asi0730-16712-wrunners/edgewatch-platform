namespace EdgeWatchPlatform.API.ProcessMonitoring.Domain.Model.Queries;

/// <summary>Sessions of an HVOF system started within the period (both bounds optional), newest first (US24).</summary>
public record GetAllSpraySessionsByHvofSystemIdQuery(int HvofSystemId, DateTimeOffset? From, DateTimeOffset? To);
