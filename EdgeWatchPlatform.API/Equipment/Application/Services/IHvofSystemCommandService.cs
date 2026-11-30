using EdgeWatchPlatform.API.Equipment.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Equipment.Domain.Model.Commands;
using EdgeWatchPlatform.API.Equipment.Domain.Model.Entities;
using EdgeWatchPlatform.API.Shared.Application.Model;

namespace EdgeWatchPlatform.API.Equipment.Application.Services;

public interface IHvofSystemCommandService
{
    Task<Result<HvofSystem>> Handle(RegisterHvofSystemCommand command, CancellationToken cancellationToken = default);
    Task<Result<HvofSubsystem>> Handle(AddSubsystemToHvofSystemCommand command, CancellationToken cancellationToken = default);
    Task<Result<HvofPart>> Handle(AddPartToSubsystemCommand command, CancellationToken cancellationToken = default);
    Task<Result<Controller>> Handle(AddControllerToHvofSystemCommand command, CancellationToken cancellationToken = default);
    Task<Result<HvofSystem>> Handle(UpdateHvofSystemCommand command, CancellationToken cancellationToken = default);
    Task<Result<HvofSubsystem>> Handle(UpdateSubsystemCommand command, CancellationToken cancellationToken = default);
    Task<Result<Controller>> Handle(UpdateControllerCommand command, CancellationToken cancellationToken = default);
    Task<Result<HvofSystem>> Handle(RemovePartFromSubsystemCommand command, CancellationToken cancellationToken = default);
    Task<Result<HvofSystem>> Handle(ChangeHvofSystemStatusCommand command, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyCollection<ControllerTag>>> Handle(ImportControllerTagsCommand command, CancellationToken cancellationToken = default);
    Task<Result<ControllerTag>> Handle(ConfirmControllerTagMappingCommand command, CancellationToken cancellationToken = default);
}
