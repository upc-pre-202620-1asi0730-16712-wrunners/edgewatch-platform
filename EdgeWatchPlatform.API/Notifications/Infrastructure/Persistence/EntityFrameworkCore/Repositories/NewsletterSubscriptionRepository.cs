using EdgeWatchPlatform.API.Notifications.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Notifications.Domain.Repositories;
using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EdgeWatchPlatform.API.Notifications.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class NewsletterSubscriptionRepository(AppDbContext context) : BaseRepository<NewsletterSubscription>(context), INewsletterSubscriptionRepository
{
    public async Task<NewsletterSubscription?> FindByEmailAsync(string email, CancellationToken cancellationToken = default) =>
        await Context.Set<NewsletterSubscription>().FirstOrDefaultAsync(s => s.Email == email, cancellationToken);
}
