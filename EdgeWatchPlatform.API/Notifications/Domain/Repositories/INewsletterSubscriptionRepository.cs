using EdgeWatchPlatform.API.Notifications.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Shared.Domain.Repositories;

namespace EdgeWatchPlatform.API.Notifications.Domain.Repositories;

public interface INewsletterSubscriptionRepository : IBaseRepository<NewsletterSubscription>
{
    Task<NewsletterSubscription?> FindByEmailAsync(string email, CancellationToken cancellationToken = default);
}
