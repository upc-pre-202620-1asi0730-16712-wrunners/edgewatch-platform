using EdgeWatchPlatform.API.Equipment.Domain.Model.Entities;
using EdgeWatchPlatform.API.Equipment.Interfaces.REST.Resources;
using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

namespace EdgeWatchPlatform.API.Equipment.Interfaces.REST.Transform;

public static class ControllerTagResourceFromEntityAssembler
{
    public static ControllerTagResource ToResourceFromEntity(ControllerTag tag) =>
        new(tag.Id, tag.ControllerId, tag.TagName, tag.DataType, tag.Description, tag.Role.ToUpperSnakeCase(),
            tag.ProposedSubsystemType?.ToUpperSnakeCase(), tag.SubsystemId, tag.Parameter, tag.MappingStatus.ToUpperSnakeCase(), tag.ConfirmedAt);
}
