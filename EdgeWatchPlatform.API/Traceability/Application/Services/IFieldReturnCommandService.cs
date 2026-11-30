using EdgeWatchPlatform.API.Shared.Application.Patterns;
using EdgeWatchPlatform.API.Traceability.Application.Errors;
using EdgeWatchPlatform.API.Traceability.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Traceability.Domain.Model.Commands;

namespace EdgeWatchPlatform.API.Traceability.Application.Services;

public interface IFieldReturnCommandService
{
    Task<Result<FieldReturn, RegisterFieldReturnError>> Handle(RegisterFieldReturnCommand command, CancellationToken cancellationToken = default);
}
