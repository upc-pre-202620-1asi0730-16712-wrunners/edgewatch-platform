using EdgeWatchPlatform.API.Shared.Domain.Model.Events;

namespace EdgeWatchPlatform.API.Traceability.Domain.Model.Events;

/// <summary>A returned component did not reach its PCR target (US43). Notifications alerts the supplier's quality engineers and the asset owner's reliability engineers.</summary>
public record PrematureFailureDetectedEvent(int SupplierOrganizationId, int ReportingOrganizationId, int ComponentId, string SerialNumber, int ServiceLifeHours,
    int PcrTargetHours, int OriginRecuperationId, IReadOnlyCollection<int> OriginSpraySessionIds) : IEvent;
