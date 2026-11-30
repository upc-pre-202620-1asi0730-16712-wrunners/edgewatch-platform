using EdgeWatchPlatform.API.Shared.Domain.Model.Errors;

namespace EdgeWatchPlatform.API.Notifications.Domain.Model.Errors;

public static class NotificationsErrors
{
    public static readonly Error AlertNotFound = Error.NotFound("Notifications.AlertNotFound", "The alert {0} was not found.");
    public static readonly Error AlertAlreadyAttended = Error.Failure("Notifications.AlertAlreadyAttended", "The alert {0} was already attended.");
    public static readonly Error DuplicateNewsletterSubscription = Error.Conflict("Notifications.DuplicateNewsletterSubscription", "The e-mail {0} is already subscribed to the newsletter.");
    public static readonly Error NewsletterServiceUnavailable = Error.Unexpected("Notifications.NewsletterServiceUnavailable", "Mailchimp is not configured or did not answer; try again later.");
    public static readonly Error NewsletterSubscriptionRejected = Error.Failure("Notifications.NewsletterSubscriptionRejected", "Mailchimp rejected the e-mail {0}.");
    public static readonly Error DatabaseError = Error.Unexpected("Notifications.DatabaseError", "A database error occurred during the notifications operation.");
    public static readonly Error InternalServerError = Error.Unexpected("Notifications.InternalServerError", "An unexpected error occurred in Notifications.");
}
