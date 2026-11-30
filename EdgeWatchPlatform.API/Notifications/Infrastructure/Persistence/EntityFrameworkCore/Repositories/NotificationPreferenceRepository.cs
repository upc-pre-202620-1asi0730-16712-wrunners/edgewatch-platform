using EdgeWatchPlatform.API.Notifications.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Notifications.Domain.Repositories;
using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EdgeWatchPlatform.API.Notifications.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class NotificationPreferenceRepository(AppDbContext context) : BaseRepository<NotificationPreference>(context), INotificationPreferenceRepository
{
    public async Task<NotificationPreference?> FindByUserIdAsync(int userId, CancellationToken cancellationToken = default) =>
        await Context.Set<NotificationPreference>().FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);

    public async Task<IEnumerable<NotificationPreference>> FindByUserIdsAsync(IReadOnlyCollection<int> userIds, CancellationToken cancellationToken = default) =>
        await Context.Set<NotificationPreference>().Where(p => userIds.Contains(p.UserId)).ToListAsync(cancellationToken);
}
