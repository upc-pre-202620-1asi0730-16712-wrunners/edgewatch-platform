namespace EdgeWatchPlatform.API.Billing.Interfaces.Rest.Resources;

public record PlanResource(int Id, string Name, string PlanType, decimal MonthlyPriceAmount, string MonthlyPriceCurrency, int MaxMonitoredSystems, int MaxTrackedComponents);
