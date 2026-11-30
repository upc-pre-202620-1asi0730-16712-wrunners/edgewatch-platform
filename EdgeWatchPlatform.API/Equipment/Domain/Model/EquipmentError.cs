namespace EdgeWatchPlatform.API.Equipment.Domain.Model;

/// <summary>Errors of the Equipment bounded context, mapped to HTTP status codes by <c>EquipmentActionResultAssembler</c>.</summary>
public enum EquipmentError
{
    None,
    HvofSystemNotFound,
    DuplicateHvofSystemCode,
    SubsystemNotFound,
    DuplicateSubsystemAlias,
    DuplicatePartSerialNumber,
    DuplicateControllerNumber,
    ControllerNotFound,
    PartNotFound,
    RecipeNotFound,
    DuplicateRecipeNumber,
    InvalidRecipeTransition,
    InvalidRecipeParameters,
    ControllerTagNotFound,
    DuplicateTagParameter,
    InvalidTagMapping,
    HvofSystemHasActiveSession,
    InvalidHvofSystemStatusTransition,
    OperationCancelled,
    DatabaseError,
    InternalServerError
}
