namespace EdgeWatchPlatform.API.Billing.Interfaces.Rest.Resources;

public record SubscriptionResource(int Id, int OrganizationId, int PlanId, DateOnly StartDate, DateOnly EndDate, string Status, int DaysToExpiry);
