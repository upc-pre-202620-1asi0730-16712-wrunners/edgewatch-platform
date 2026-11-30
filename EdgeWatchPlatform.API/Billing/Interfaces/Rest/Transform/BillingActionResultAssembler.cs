using EdgeWatchPlatform.API.Billing.Domain.Model;
using EdgeWatchPlatform.API.Shared.Application.Model;
using EdgeWatchPlatform.API.Shared.Domain.Model.Errors;
using EdgeWatchPlatform.API.Shared.Interfaces.Rest.ProblemDetails;
using Microsoft.AspNetCore.Mvc;

namespace EdgeWatchPlatform.API.Billing.Interfaces.Rest.Transform;

public static class BillingActionResultAssembler
{
    public static int ToStatusCodeFromBillingError(BillingError error) => error switch
    {
        BillingError.PlanNotFound => StatusCodes.Status404NotFound,
        BillingError.SubscriptionNotFound => StatusCodes.Status404NotFound,
        BillingError.OrganizationNotFound => StatusCodes.Status404NotFound,
        BillingError.PlanNotCompatibleWithOrganization => StatusCodes.Status422UnprocessableEntity,
        BillingError.PlanAlreadyActive => StatusCodes.Status409Conflict,
        BillingError.Forbidden => StatusCodes.Status403Forbidden,
        BillingError.OperationCancelled => StatusCodes.Status409Conflict,
        BillingError.DatabaseError => StatusCodes.Status500InternalServerError,
        BillingError.InternalServerError => StatusCodes.Status500InternalServerError,
        _ => StatusCodes.Status400BadRequest
    };

    public static IActionResult ToActionResultFromResult<T>(ControllerBase controller, Result<T> result,
        ProblemDetailsFactory problemDetailsFactory, Func<T, IActionResult> successAction, params object[] detailArguments)
    {
        if (result.IsSuccess) return successAction(result.Value!);
        var error = result.Error is BillingError billingError ? billingError : BillingError.InternalServerError;
        return problemDetailsFactory.CreateProblemDetails(controller, ToStatusCodeFromBillingError(error), error, result.DomainError, detailArguments);
    }

    public static IActionResult ToActionResultFromError(ControllerBase controller, BillingError error, Error domainError,
        ProblemDetailsFactory problemDetailsFactory, params object[] detailArguments) =>
        problemDetailsFactory.CreateProblemDetails(controller, ToStatusCodeFromBillingError(error), error, domainError, detailArguments);
}
