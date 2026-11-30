namespace EdgeWatchPlatform.API.Billing.Interfaces.Acl;

/// <summary>Anti-corruption layer of Billing: what other bounded contexts may ask about subscriptions.</summary>
public interface IBillingContextFacade
{
    /// <summary>True when the organization has an ACTIVE subscription that has not expired.</summary>
    Task<bool> HasActiveSubscription(int organizationId, CancellationToken cancellationToken = default);
}
