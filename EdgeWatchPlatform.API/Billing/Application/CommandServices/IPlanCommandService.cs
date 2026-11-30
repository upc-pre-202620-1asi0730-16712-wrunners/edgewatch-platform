using EdgeWatchPlatform.API.Billing.Domain.Model.Commands;

namespace EdgeWatchPlatform.API.Billing.Application.CommandServices;

public interface IPlanCommandService
{
    Task Handle(SeedDefaultPlansCommand command, CancellationToken cancellationToken = default);
}
