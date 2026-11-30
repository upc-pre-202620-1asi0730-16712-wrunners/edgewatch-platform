using System.Net.Mime;
using EdgeWatchPlatform.API.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using EdgeWatchPlatform.API.Notifications.Application.CommandServices;
using EdgeWatchPlatform.API.Notifications.Application.QueryServices;
using EdgeWatchPlatform.API.Notifications.Domain.Model.Queries;
using EdgeWatchPlatform.API.Notifications.Interfaces.Rest.Resources;
using EdgeWatchPlatform.API.Notifications.Interfaces.Rest.Transform;
using EdgeWatchPlatform.API.Shared.Interfaces.Rest.ProblemDetails;
using Microsoft.AspNetCore.Mvc;
using IamUser = EdgeWatchPlatform.API.Iam.Domain.Model.Aggregates.User;

namespace EdgeWatchPlatform.API.Notifications.Interfaces.Rest;

/// <summary>Notification preferences of the signed-in user (US33): which alert types and channels they receive.</summary>
[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Notification Preferences")]
public class NotificationPreferencesController(
    INotificationPreferenceCommandService commandService,
    INotificationPreferenceQueryService queryService,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    /// <summary>Gets the preferences of the signed-in user (created with the defaults on first access).</summary>
    [HttpGet]
    [EndpointSummary("Get the notification preferences of the signed-in user")]
    [ProducesResponseType(typeof(NotificationPreferenceResource), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetNotificationPreferences(CancellationToken cancellationToken)
    {
        var user = (IamUser)HttpContext.Items["User"]!;
        var preference = await queryService.Handle(new GetNotificationPreferenceByUserIdQuery(user.Id, user.OrganizationId), cancellationToken);
        return Ok(NotificationPreferenceResourceFromEntityAssembler.ToResourceFromEntity(preference));
    }

    /// <summary>Replaces the preferences of the signed-in user.</summary>
    [HttpPut]
    [EndpointSummary("Update the notification preferences of the signed-in user")]
    [ProducesResponseType(typeof(NotificationPreferenceResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateNotificationPreferences([FromBody] UpdateNotificationPreferenceResource resource, CancellationToken cancellationToken)
    {
        var user = (IamUser)HttpContext.Items["User"]!;
        var command = UpdateNotificationPreferenceCommandFromResourceAssembler.ToCommandFromResource(user.Id, user.OrganizationId, resource);
        var result = await commandService.Handle(command, cancellationToken);
        return NotificationsActionResultAssembler.ToActionResultFromResult(this, result, problemDetailsFactory,
            preference => Ok(NotificationPreferenceResourceFromEntityAssembler.ToResourceFromEntity(preference)), user.Id);
    }
}
