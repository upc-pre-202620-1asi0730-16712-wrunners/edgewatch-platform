using EdgeWatchPlatform.API.Billing.Domain.Model.Events;
using EdgeWatchPlatform.API.Billing.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Shared.Domain.Model.Aggregates.Internal;

namespace EdgeWatchPlatform.API.Billing.Domain.Model.Aggregates;

/// <summary>The subscription of an organization to a plan for one year. Only one subscription is ACTIVE per organization.</summary>
public partial class Subscription : AggregateRoot
{
    protected Subscription()
    {
    }

    public Subscription(int organizationId, Plan plan, DateOnly startDate) : this()
    {
        ArgumentNullException.ThrowIfNull(plan);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(organizationId);
        OrganizationId = organizationId;
        PlanId = plan.Id;
        StartDate = startDate;
        EndDate = startDate.AddYears(1).AddDays(-1);
        Status = SubscriptionStatus.Active;
        AddDomainEvent(new SubscriptionActivatedEvent(OrganizationId, PlanId, plan.Name, EndDate));
    }

    public int Id { get; private set; }
    public int OrganizationId { get; private set; }
    public int PlanId { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    public SubscriptionStatus Status { get; private set; }

    public bool IsActive => Status == SubscriptionStatus.Active;

    /// <summary>Days until the end date (negative when already past).</summary>
    public int DaysToExpiry(DateOnly today) => EndDate.DayNumber - today.DayNumber;

    /// <summary>ACTIVE → EXPIRED once the end date is past. Returns true when the status changed.</summary>
    public bool TryExpire(DateOnly today)
    {
        if (!IsActive || today <= EndDate) return false;
        Status = SubscriptionStatus.Expired;
        return true;
    }

    /// <summary>ACTIVE → CANCELLED when the organization selects another plan. Returns false otherwise.</summary>
    public bool TryCancel()
    {
        if (!IsActive) return false;
        Status = SubscriptionStatus.Cancelled;
        return true;
    }
}
