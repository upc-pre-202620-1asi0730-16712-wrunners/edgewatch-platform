using EdgeWatchPlatform.API.Notifications.Domain.Model;
using EdgeWatchPlatform.API.Shared.Application.Model;
using EdgeWatchPlatform.API.Shared.Domain.Model.Errors;
using EdgeWatchPlatform.API.Shared.Interfaces.Rest.ProblemDetails;
using Microsoft.AspNetCore.Mvc;

namespace EdgeWatchPlatform.API.Notifications.Interfaces.Rest.Transform;

public static class NotificationsActionResultAssembler
{
    public static int ToStatusCodeFromNotificationsError(NotificationsError error) => error switch
    {
        NotificationsError.AlertNotFound => StatusCodes.Status404NotFound,
        NotificationsError.AlertAlreadyAttended => StatusCodes.Status422UnprocessableEntity,
        NotificationsError.DuplicateNewsletterSubscription => StatusCodes.Status409Conflict,
        NotificationsError.NewsletterServiceUnavailable => StatusCodes.Status503ServiceUnavailable,
        NotificationsError.NewsletterSubscriptionRejected => StatusCodes.Status422UnprocessableEntity,
        NotificationsError.OperationCancelled => StatusCodes.Status409Conflict,
        NotificationsError.DatabaseError => StatusCodes.Status500InternalServerError,
        NotificationsError.InternalServerError => StatusCodes.Status500InternalServerError,
        _ => StatusCodes.Status400BadRequest
    };

    public static IActionResult ToActionResultFromResult<T>(ControllerBase controller, Result<T> result,
        ProblemDetailsFactory problemDetailsFactory, Func<T, IActionResult> successAction, params object[] detailArguments)
    {
        if (result.IsSuccess) return successAction(result.Value!);
        var error = result.Error is NotificationsError notificationsError ? notificationsError : NotificationsError.InternalServerError;
        return problemDetailsFactory.CreateProblemDetails(controller, ToStatusCodeFromNotificationsError(error), error, result.DomainError, detailArguments);
    }

    public static IActionResult ToActionResultFromError(ControllerBase controller, NotificationsError error, Error domainError,
        ProblemDetailsFactory problemDetailsFactory, params object[] detailArguments) =>
        problemDetailsFactory.CreateProblemDetails(controller, ToStatusCodeFromNotificationsError(error), error, domainError, detailArguments);
}
