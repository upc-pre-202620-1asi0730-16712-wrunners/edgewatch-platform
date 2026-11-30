using EdgeWatchPlatform.API.Notifications.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Notifications.Domain.Model.Commands;
using EdgeWatchPlatform.API.Shared.Application.Model;

namespace EdgeWatchPlatform.API.Notifications.Application.CommandServices;

public interface INewsletterSubscriptionCommandService
{
    Task<Result<NewsletterSubscription>> Handle(SubscribeToNewsletterCommand command, CancellationToken cancellationToken = default);
}
