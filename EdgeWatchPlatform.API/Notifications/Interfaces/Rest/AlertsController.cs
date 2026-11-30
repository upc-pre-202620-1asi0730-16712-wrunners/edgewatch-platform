using System.Net.Mime;
using EdgeWatchPlatform.API.Iam.Domain.Model.Entities;
using EdgeWatchPlatform.API.Iam.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using EdgeWatchPlatform.API.Notifications.Application.CommandServices;
using EdgeWatchPlatform.API.Notifications.Application.QueryServices;
using EdgeWatchPlatform.API.Notifications.Domain.Model;
using EdgeWatchPlatform.API.Notifications.Domain.Model.Commands;
using EdgeWatchPlatform.API.Notifications.Domain.Model.Errors;
using EdgeWatchPlatform.API.Notifications.Domain.Model.Queries;
using EdgeWatchPlatform.API.Notifications.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Notifications.Interfaces.Rest.Resources;
using EdgeWatchPlatform.API.Notifications.Interfaces.Rest.Transform;
using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using EdgeWatchPlatform.API.Shared.Interfaces.Rest.ProblemDetails;
using Microsoft.AspNetCore.Mvc;
using IamUser = EdgeWatchPlatform.API.Iam.Domain.Model.Aggregates.User;

namespace EdgeWatchPlatform.API.Notifications.Interfaces.Rest;

/// <summary>Alerts addressed to the roles of the signed-in user (TS17) and their attention (US34).</summary>
[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Alerts")]
public class AlertsController(
    IAlertCommandService commandService,
    IAlertQueryService queryService,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    /// <summary>Lists the alerts of the organization addressed to any role of the signed-in user, newest first. Optional filters: status (GENERATED, ATTENDED) and severity (WARNING, CRITICAL).</summary>
    [HttpGet]
    [EndpointSummary("Get the alerts of the signed-in user")]
    [ProducesResponseType(typeof(IEnumerable<AlertResource>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllAlerts([FromQuery] string? status, [FromQuery] string? severity, CancellationToken cancellationToken)
    {
        var user = (IamUser)HttpContext.Items["User"]!;
        AlertStatus? statusFilter = status.IsValidEnum<AlertStatus>() ? status!.ToEnum<AlertStatus>() : null;
        AlertSeverity? severityFilter = severity.IsValidEnum<AlertSeverity>() ? severity!.ToEnum<AlertSeverity>() : null;
        var alerts = await queryService.Handle(new GetAllAlertsByOrganizationIdQuery(user.OrganizationId, RoleNamesOf(user), statusFilter, severityFilter), cancellationToken);
        return Ok(alerts.Select(AlertResourceFromEntityAssembler.ToResourceFromEntity));
    }

    /// <summary>Gets an alert by id. Alerts of other organizations are reported as not found.</summary>
    [HttpGet("{id:int}", Name = "GetAlertById")]
    [EndpointSummary("Get an alert by id")]
    [ProducesResponseType(typeof(AlertResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAlertById(int id, CancellationToken cancellationToken)
    {
        var user = (IamUser)HttpContext.Items["User"]!;
        var alert = await queryService.Handle(new GetAlertByIdQuery(id), cancellationToken);
        return alert is null || alert.OrganizationId != user.OrganizationId
            ? NotificationsActionResultAssembler.ToActionResultFromError(this, NotificationsError.AlertNotFound, NotificationsErrors.AlertNotFound, problemDetailsFactory, id)
            : Ok(AlertResourceFromEntityAssembler.ToResourceFromEntity(alert));
    }

    /// <summary>Marks an alert as attended by the signed-in user (GENERATED → ATTENDED).</summary>
    [HttpPatch("{id:int}/attention")]
    [EndpointSummary("Attend an alert")]
    [ProducesResponseType(typeof(AlertResource), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AttendAlert(int id, CancellationToken cancellationToken)
    {
        var user = (IamUser)HttpContext.Items["User"]!;
        var existing = await queryService.Handle(new GetAlertByIdQuery(id), cancellationToken);
        if (existing is null || existing.OrganizationId != user.OrganizationId)
            return NotificationsActionResultAssembler.ToActionResultFromError(this, NotificationsError.AlertNotFound, NotificationsErrors.AlertNotFound, problemDetailsFactory, id);
        var result = await commandService.Handle(new AttendAlertCommand(id, user.Id), cancellationToken);
        return NotificationsActionResultAssembler.ToActionResultFromResult(this, result, problemDetailsFactory,
            alert => Ok(AlertResourceFromEntityAssembler.ToResourceFromEntity(alert)), id);
    }

    /// <summary>Role names of the user in the ROLE_* form used by the alerts.</summary>
    private static IReadOnlyCollection<string> RoleNamesOf(IamUser user) =>
        Enum.GetValues<Roles>().Where(r => user.HasRole(Role.ToIdFromName(r))).Select(r => r.ToUpperSnakeCase()).ToList();
}
