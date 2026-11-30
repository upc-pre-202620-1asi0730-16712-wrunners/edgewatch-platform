namespace EdgeWatchPlatform.API.ProcessMonitoring.Interfaces.Acl;

/// <summary>Anti-corruption layer of Process Monitoring: what other bounded contexts may ask about spray sessions.</summary>
public interface IProcessMonitoringContextFacade
{
    /// <summary>True when the HVOF system has a session in ACTIVE status.</summary>
    Task<bool> ExistsActiveSpraySessionByHvofSystemId(int hvofSystemId, CancellationToken cancellationToken = default);
}
