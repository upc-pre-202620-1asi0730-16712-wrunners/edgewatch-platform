using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using EdgeWatchPlatform.API.Traceability.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Traceability.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EdgeWatchPlatform.API.Traceability.Infrastructure.Persistence.EntityFrameworkCore.Repositories;

public class FieldReturnRepository(AppDbContext context) : BaseRepository<FieldReturn>(context), IFieldReturnRepository
{
    public async Task<IEnumerable<FieldReturn>> FindByComponentIdAsync(int componentId, CancellationToken cancellationToken = default) =>
        await Context.Set<FieldReturn>().Where(f => f.ComponentId == componentId).OrderByDescending(f => f.ReturnedAt).ThenByDescending(f => f.Id).ToListAsync(cancellationToken);

    public async Task<IEnumerable<FieldReturn>> FindByOrganizationIdAndPeriodAsync(int organizationId, bool asSupplier, DateOnly? from, DateOnly? to,
        CancellationToken cancellationToken = default)
    {
        var query = asSupplier
            ? Context.Set<FieldReturn>().Where(f => f.SupplierOrganizationId == organizationId)
            : Context.Set<FieldReturn>().Join(Context.Set<Customer>(), f => f.CustomerId, c => c.Id, (f, c) => new { f, c })
                .Where(x => x.c.LinkedAssetOwnerOrganizationId == organizationId).Select(x => x.f);
        if (from is not null) query = query.Where(f => f.ReturnedAt >= from);
        if (to is not null) query = query.Where(f => f.ReturnedAt <= to);
        return await query.OrderByDescending(f => f.ReturnedAt).ToListAsync(cancellationToken);
    }
}
