using EdgeWatchPlatform.API.Billing.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Billing.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Billing.Domain.Repositories;
using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EdgeWatchPlatform.API.Billing.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class SubscriptionRepository(AppDbContext context) : BaseRepository<Subscription>(context), ISubscriptionRepository
{
    public async Task<IEnumerable<Subscription>> FindByOrganizationIdAsync(int organizationId, CancellationToken cancellationToken = default) =>
        await Context.Set<Subscription>().Where(s => s.OrganizationId == organizationId).OrderByDescending(s => s.StartDate).ThenByDescending(s => s.Id).ToListAsync(cancellationToken);

    public async Task<Subscription?> FindActiveByOrganizationIdAsync(int organizationId, CancellationToken cancellationToken = default) =>
        await Context.Set<Subscription>().Where(s => s.OrganizationId == organizationId && s.Status == SubscriptionStatus.Active)
            .OrderByDescending(s => s.Id).FirstOrDefaultAsync(cancellationToken);
}
