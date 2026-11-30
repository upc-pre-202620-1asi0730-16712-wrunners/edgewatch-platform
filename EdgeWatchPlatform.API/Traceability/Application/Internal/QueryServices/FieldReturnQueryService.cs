using EdgeWatchPlatform.API.Traceability.Application.Services;
using EdgeWatchPlatform.API.Traceability.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Traceability.Domain.Model.Queries;
using EdgeWatchPlatform.API.Traceability.Domain.Repositories;

namespace EdgeWatchPlatform.API.Traceability.Application.Internal.QueryServices;

public class FieldReturnQueryService(IFieldReturnRepository fieldReturnRepository) : IFieldReturnQueryService
{
    public async Task<IEnumerable<FieldReturn>> Handle(GetAllFieldReturnsByComponentIdQuery query, CancellationToken cancellationToken = default) =>
        await fieldReturnRepository.FindByComponentIdAsync(query.ComponentId, cancellationToken);

    public async Task<IEnumerable<FieldReturn>> Handle(GetAllFieldReturnsByPeriodQuery query, CancellationToken cancellationToken = default) =>
        await fieldReturnRepository.FindByOrganizationIdAndPeriodAsync(query.OrganizationId, query.AsSupplier, query.From, query.To, cancellationToken);
}
