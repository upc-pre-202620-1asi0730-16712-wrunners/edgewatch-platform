using EdgeWatchPlatform.API.Shared.Domain.Model.Errors;

namespace EdgeWatchPlatform.API.Billing.Domain.Model.Errors;

public static class BillingErrors
{
    public static readonly Error PlanNotFound = Error.NotFound("Billing.PlanNotFound", "The plan {0} was not found.");
    public static readonly Error SubscriptionNotFound = Error.NotFound("Billing.SubscriptionNotFound", "The subscription {0} was not found.");
    public static readonly Error OrganizationNotFound = Error.NotFound("Billing.OrganizationNotFound", "The organization {0} was not found.");
    public static readonly Error PlanNotCompatibleWithOrganization = Error.Failure("Billing.PlanNotCompatibleWithOrganization", "The plan {0} is not available for the type of the organization.");
    public static readonly Error PlanAlreadyActive = Error.Conflict("Billing.PlanAlreadyActive", "The organization already has an active subscription to the plan {0}.");
    public static readonly Error Forbidden = Error.Forbidden("Billing.Forbidden", "Only organization administrators manage the subscription.");
    public static readonly Error DatabaseError = Error.Unexpected("Billing.DatabaseError", "A database error occurred during the billing operation.");
    public static readonly Error InternalServerError = Error.Unexpected("Billing.InternalServerError", "An unexpected error occurred in Billing.");
}
