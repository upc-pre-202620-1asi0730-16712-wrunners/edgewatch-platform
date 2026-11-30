namespace EdgeWatchPlatform.API.Equipment.Interfaces.REST.Resources;

public record ControllerTagResource(int Id, int ControllerId, string TagName, string DataType, string Description, string Role, string? ProposedSubsystemType,
    int? SubsystemId, string? Parameter, string MappingStatus, DateTimeOffset? ConfirmedAt);
