using EdgeWatchPlatform.API.Notifications.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Notifications.Domain.Model.Commands;
using EdgeWatchPlatform.API.Shared.Application.Model;

namespace EdgeWatchPlatform.API.Notifications.Application.CommandServices;

public interface IAlertCommandService
{
    /// <summary>Raises an alert unless the same source/reference was alerted within the repeat window; null when skipped. Does not commit: it joins the unit of work of the event that raised it.</summary>
    Task<Alert?> Handle(RaiseAlertCommand command, CancellationToken cancellationToken = default);

    Task<Result<Alert>> Handle(AttendAlertCommand command, CancellationToken cancellationToken = default);
}
