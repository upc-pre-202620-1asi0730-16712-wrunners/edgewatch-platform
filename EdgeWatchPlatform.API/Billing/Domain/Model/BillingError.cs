namespace EdgeWatchPlatform.API.Billing.Domain.Model;

/// <summary>Errors of the Billing bounded context, mapped to HTTP status codes by <c>BillingActionResultAssembler</c>.</summary>
public enum BillingError
{
    None,
    PlanNotFound,
    SubscriptionNotFound,
    OrganizationNotFound,
    PlanNotCompatibleWithOrganization,
    PlanAlreadyActive,
    Forbidden,
    OperationCancelled,
    DatabaseError,
    InternalServerError
}
