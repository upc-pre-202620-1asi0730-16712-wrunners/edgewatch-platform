namespace EdgeWatchPlatform.API.Notifications.Domain.Model;

/// <summary>Errors of the Notifications bounded context, mapped to HTTP status codes by <c>NotificationsActionResultAssembler</c>.</summary>
public enum NotificationsError
{
    None,
    AlertNotFound,
    AlertAlreadyAttended,
    DuplicateNewsletterSubscription,
    NewsletterServiceUnavailable,
    NewsletterSubscriptionRejected,
    OperationCancelled,
    DatabaseError,
    InternalServerError
}
