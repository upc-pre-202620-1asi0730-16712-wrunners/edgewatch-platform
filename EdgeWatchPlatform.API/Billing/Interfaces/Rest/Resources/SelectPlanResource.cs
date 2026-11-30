using System.ComponentModel.DataAnnotations;

namespace EdgeWatchPlatform.API.Billing.Interfaces.Rest.Resources;

/// <summary>Request body to subscribe the signed-in user's organization to a plan.</summary>
public record SelectPlanResource([Range(1, int.MaxValue, ErrorMessage = "InvalidPlanId")] int PlanId);
