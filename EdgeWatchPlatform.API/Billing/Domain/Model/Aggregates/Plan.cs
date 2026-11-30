using EdgeWatchPlatform.API.Billing.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Shared.Domain.Model.Aggregates.Internal;

namespace EdgeWatchPlatform.API.Billing.Domain.Model.Aggregates;

/// <summary>A commercial plan of the platform: price per month and the capacity it grants (monitored systems or tracked components).</summary>
public partial class Plan : AggregateRoot
{
    protected Plan()
    {
        Name = string.Empty;
        MonthlyPriceCurrency = "USD";
    }

    public Plan(string name, PlanType planType, decimal monthlyPriceAmount, string monthlyPriceCurrency, int maxMonitoredSystems, int maxTrackedComponents) : this()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfNegative(monthlyPriceAmount);
        ArgumentOutOfRangeException.ThrowIfNegative(maxMonitoredSystems);
        ArgumentOutOfRangeException.ThrowIfNegative(maxTrackedComponents);
        Name = name.Trim();
        PlanType = planType;
        MonthlyPriceAmount = monthlyPriceAmount;
        MonthlyPriceCurrency = string.IsNullOrWhiteSpace(monthlyPriceCurrency) ? "USD" : monthlyPriceCurrency.Trim().ToUpperInvariant();
        MaxMonitoredSystems = maxMonitoredSystems;
        MaxTrackedComponents = maxTrackedComponents;
    }

    public int Id { get; private set; }
    public string Name { get; private set; }
    public PlanType PlanType { get; private set; }
    public decimal MonthlyPriceAmount { get; private set; }
    public string MonthlyPriceCurrency { get; private set; }
    public int MaxMonitoredSystems { get; private set; }
    public int MaxTrackedComponents { get; private set; }

    public Money MonthlyPrice => new(MonthlyPriceAmount, MonthlyPriceCurrency);

    /// <summary>OPERATOR plans serve RECUPERATION_SUPPLIER organizations; ASSET_OWNER plans serve ASSET_OWNER organizations.</summary>
    public bool IsCompatibleWith(string organizationType) => PlanType switch
    {
        PlanType.Operator => organizationType == "RECUPERATION_SUPPLIER",
        PlanType.AssetOwner => organizationType == "ASSET_OWNER",
        _ => false
    };
}
