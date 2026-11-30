using EdgeWatchPlatform.API.Shared.Domain.Repositories;
using EdgeWatchPlatform.API.Traceability.Domain.Model.Aggregates;

namespace EdgeWatchPlatform.API.Traceability.Domain.Repositories;

public interface IRecoveredComponentRepository : IBaseRepository<RecoveredComponent>
{
    Task<IEnumerable<RecoveredComponent>> FindByCustomerIdAsync(int customerId, CancellationToken cancellationToken = default);
    /// <summary>Components of every customer of the supplier organization.</summary>
    Task<IEnumerable<RecoveredComponent>> FindBySupplierOrganizationIdAsync(int supplierOrganizationId, CancellationToken cancellationToken = default);

    /// <summary>Components of every customer linked to the asset owner organization (US39).</summary>
    Task<IEnumerable<RecoveredComponent>> FindByLinkedAssetOwnerOrganizationIdAsync(int assetOwnerOrganizationId, CancellationToken cancellationToken = default);

    Task<bool> ExistsByCustomerIdAndSerialNumberAsync(int customerId, string serialNumber, CancellationToken cancellationToken = default);
}
