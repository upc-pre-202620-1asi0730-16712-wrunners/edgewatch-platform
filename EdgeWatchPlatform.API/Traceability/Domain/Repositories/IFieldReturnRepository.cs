using EdgeWatchPlatform.API.Shared.Domain.Repositories;
using EdgeWatchPlatform.API.Traceability.Domain.Model.Aggregates;

namespace EdgeWatchPlatform.API.Traceability.Domain.Repositories;

public interface IFieldReturnRepository : IBaseRepository<FieldReturn>
{
    Task<IEnumerable<FieldReturn>> FindByComponentIdAsync(int componentId, CancellationToken cancellationToken = default);

    /// <summary>Returns of the supplier organization (or of the asset owner organization that registered them) within the period.</summary>
    Task<IEnumerable<FieldReturn>> FindByOrganizationIdAndPeriodAsync(int organizationId, bool asSupplier, DateOnly? from, DateOnly? to, CancellationToken cancellationToken = default);
}
