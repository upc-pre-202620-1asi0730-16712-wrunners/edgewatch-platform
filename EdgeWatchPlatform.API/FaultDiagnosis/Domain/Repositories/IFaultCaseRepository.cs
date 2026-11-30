using EdgeWatchPlatform.API.FaultDiagnosis.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.FaultDiagnosis.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Shared.Domain.Repositories;

namespace EdgeWatchPlatform.API.FaultDiagnosis.Domain.Repositories;

public interface IFaultCaseRepository : IBaseRepository<FaultCase>
{
    Task<IEnumerable<FaultCase>> FindByOrganizationIdAsync(int organizationId, int? spraySessionId, FaultCaseStatus? status, int? hvofSystemId = null, string? parameter = null,
        bool? recurring = null, CancellationToken cancellationToken = default);

    /// <summary>Cases of the same system, parameter and band since an instant (pending ones in the current unit of work included), for the recurrence rule.</summary>
    Task<int> CountByHvofSystemIdAndParameterAndBandSinceAsync(int hvofSystemId, string parameter, FaultBand band, long sinceEpochMillis, CancellationToken cancellationToken = default);

    /// <summary>Cases grouped by system, parameter and band within a period (US38).</summary>
    Task<IEnumerable<FaultFrequencyEntry>> FindFrequencyByOrganizationIdAsync(int organizationId, long? fromEpochMillis, long? toEpochMillis, int? hvofSystemId, CancellationToken cancellationToken = default);

    /// <summary>Latest case of the same session, parameter and band (for the cooldown).</summary>
    Task<FaultCase?> FindLatestBySpraySessionIdAndParameterAndBandAsync(int spraySessionId, string parameter, FaultBand band, CancellationToken cancellationToken = default);
}
