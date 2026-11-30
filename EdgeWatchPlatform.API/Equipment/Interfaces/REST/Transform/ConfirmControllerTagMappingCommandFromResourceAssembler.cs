using EdgeWatchPlatform.API.Equipment.Domain.Model.Commands;
using EdgeWatchPlatform.API.Equipment.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Equipment.Interfaces.REST.Resources;
using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

namespace EdgeWatchPlatform.API.Equipment.Interfaces.REST.Transform;

public static class ConfirmControllerTagMappingCommandFromResourceAssembler
{
    public static ConfirmControllerTagMappingCommand ToCommandFromResource(int hvofSystemId, int controllerId, int tagId, ConfirmControllerTagMappingResource resource) =>
        new(hvofSystemId, controllerId, tagId, resource.Role.ToEnum<TagRole>(), resource.SubsystemId, resource.Parameter);
}
