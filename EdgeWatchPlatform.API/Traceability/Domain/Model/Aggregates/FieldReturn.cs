using EdgeWatchPlatform.API.Shared.Domain.Model.Aggregates.Internal;
using EdgeWatchPlatform.API.Traceability.Domain.Model.Events;
using EdgeWatchPlatform.API.Traceability.Domain.Model.ValueObjects;

namespace EdgeWatchPlatform.API.Traceability.Domain.Model.Aggregates;

/// <summary>
///     The return of a delivered component from the field (US40). The service life is the hourmeter at return minus the hourmeter
///     at entry of the recuperation that delivered it; compared with the PCR target it yields the <see cref="PcrOutcome"/> (US42, US43).
/// </summary>
public partial class FieldReturn : AggregateRoot
{
    private readonly List<OriginSession> _originSessions = [];

    protected FieldReturn()
    {
        Reason = string.Empty;
    }

    public FieldReturn(RecoveredComponent component, Recuperation originRecuperation, int registeredByUserId, int registeredByOrganizationId,
        int hourmeterAtReturn, DateOnly returnedAt, string reason) : this()
    {
        ArgumentNullException.ThrowIfNull(component);
        ArgumentNullException.ThrowIfNull(originRecuperation);
        ArgumentException.ThrowIfNullOrWhiteSpace(reason);
        if (hourmeterAtReturn < originRecuperation.HourmeterAtEntry)
            throw new ArgumentOutOfRangeException(nameof(hourmeterAtReturn), "The hourmeter at return cannot be lower than the hourmeter at entry of the recuperation.");
        ComponentId = component.Id;
        CustomerId = component.CustomerId;
        SupplierOrganizationId = originRecuperation.SupplierOrganizationId;
        OriginRecuperationId = originRecuperation.Id;
        RegisteredByUserId = registeredByUserId;
        RegisteredByOrganizationId = registeredByOrganizationId;
        HourmeterAtDelivery = originRecuperation.HourmeterAtEntry;
        HourmeterAtReturn = hourmeterAtReturn;
        ReturnedAt = returnedAt;
        Reason = reason.Trim();
        PcrTargetHours = component.PcrTargetHours;
        ServiceLifeHours = hourmeterAtReturn - originRecuperation.HourmeterAtEntry;
        Outcome = PcrTargetHours <= 0 ? PcrOutcome.NotEvaluable : ServiceLifeHours >= PcrTargetHours ? PcrOutcome.Achieved : PcrOutcome.PrematureFailure;
        foreach (var session in originRecuperation.LinkedSessions) _originSessions.Add(new OriginSession(session.SessionId));
        if (Outcome == PcrOutcome.PrematureFailure)
            AddDomainEvent(new PrematureFailureDetectedEvent(SupplierOrganizationId, RegisteredByOrganizationId, ComponentId, component.SerialNumber,
                ServiceLifeHours, PcrTargetHours, OriginRecuperationId, _originSessions.Select(s => s.SessionId).ToList()));
    }

    public int Id { get; private set; }
    public int ComponentId { get; private set; }
    public int CustomerId { get; private set; }
    public int SupplierOrganizationId { get; private set; }
    public int OriginRecuperationId { get; private set; }
    public int RegisteredByUserId { get; private set; }
    public int RegisteredByOrganizationId { get; private set; }
    public int HourmeterAtDelivery { get; private set; }
    public int HourmeterAtReturn { get; private set; }
    public DateOnly ReturnedAt { get; private set; }
    public string Reason { get; private set; }
    public int PcrTargetHours { get; private set; }
    public int ServiceLifeHours { get; private set; }
    public PcrOutcome Outcome { get; private set; }
    public IReadOnlyCollection<OriginSession> OriginSessions => _originSessions.AsReadOnly();
}
