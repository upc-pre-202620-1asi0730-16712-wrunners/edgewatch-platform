using EdgeWatchPlatform.API.Equipment.Domain.Model.ValueObjects;

namespace EdgeWatchPlatform.API.Equipment.Domain.Model.Commands;

/// <summary>Confirms or corrects the mapping proposed for a tag.</summary>
public record ConfirmControllerTagMappingCommand(int HvofSystemId, int ControllerId, int TagId, TagRole Role, int? SubsystemId, string? Parameter);
