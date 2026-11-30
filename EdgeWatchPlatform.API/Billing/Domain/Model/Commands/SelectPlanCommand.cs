namespace EdgeWatchPlatform.API.Billing.Domain.Model.Commands;

/// <summary>Subscribes the organization to a plan for one year starting today; the previous ACTIVE subscription is cancelled.</summary>
public record SelectPlanCommand(int OrganizationId, int PlanId);
