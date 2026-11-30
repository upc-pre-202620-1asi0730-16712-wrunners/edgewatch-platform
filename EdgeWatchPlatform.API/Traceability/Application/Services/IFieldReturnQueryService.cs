using EdgeWatchPlatform.API.Traceability.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Traceability.Domain.Model.Queries;

namespace EdgeWatchPlatform.API.Traceability.Application.Services;

public interface IFieldReturnQueryService
{
    Task<IEnumerable<FieldReturn>> Handle(GetAllFieldReturnsByComponentIdQuery query, CancellationToken cancellationToken = default);
    Task<IEnumerable<FieldReturn>> Handle(GetAllFieldReturnsByPeriodQuery query, CancellationToken cancellationToken = default);
}
