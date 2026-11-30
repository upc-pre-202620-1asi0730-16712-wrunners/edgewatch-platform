using EdgeWatchPlatform.API.Shared.Application.Patterns;
using EdgeWatchPlatform.API.Shared.Interfaces.ASP.Configuration;
using EdgeWatchPlatform.API.Traceability.Application.Errors;
using EdgeWatchPlatform.API.Traceability.Domain.Model.Aggregates;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace EdgeWatchPlatform.API.Traceability.Interfaces.REST.Transform;

public static class ActionResultFromRegisterFieldReturnResultAssembler
{
    public static IActionResult ToActionResult(Result<FieldReturn, RegisterFieldReturnError> result, IStringLocalizer localizer, HttpRequest request) =>
        result.Fold<IActionResult>(
            fieldReturn => new CreatedResult($"/api/v1/components/{fieldReturn.ComponentId}/field-returns", FieldReturnResourceFromEntityAssembler.ToResourceFromEntity(fieldReturn)),
            error => error switch
            {
                RegisterFieldReturnError.ComponentNotFound => LocalizedProblemDetails.Create(localizer, StatusCodes.Status404NotFound, "NotFoundTitle", "ComponentNotFound", request.Path),
                RegisterFieldReturnError.ComponentNotDelivered => LocalizedProblemDetails.Create(localizer, StatusCodes.Status422UnprocessableEntity, "UnprocessableTitle", "ComponentNotDelivered", request.Path),
                RegisterFieldReturnError.HourmeterBelowDelivery => LocalizedProblemDetails.Create(localizer, StatusCodes.Status422UnprocessableEntity, "UnprocessableTitle", "HourmeterBelowDelivery", request.Path),
                RegisterFieldReturnError.Forbidden => LocalizedProblemDetails.Create(localizer, StatusCodes.Status403Forbidden, "ForbiddenTitle", "ComponentForbidden", request.Path),
                _ => LocalizedProblemDetails.Create(localizer, StatusCodes.Status500InternalServerError, "UnexpectedErrorTitle", "UnexpectedErrorDetail", request.Path)
            });
}
