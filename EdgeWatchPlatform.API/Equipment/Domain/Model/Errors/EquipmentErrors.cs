using EdgeWatchPlatform.API.Shared.Domain.Model.Errors;

namespace EdgeWatchPlatform.API.Equipment.Domain.Model.Errors;

/// <summary>Domain errors of the Equipment bounded context.</summary>
public static class EquipmentErrors
{
    public static readonly Error HvofSystemNotFound =
        Error.NotFound("Equipment.HvofSystemNotFound", "The HVOF system {0} was not found.");

    public static readonly Error DuplicateHvofSystemCode =
        Error.Conflict("Equipment.DuplicateHvofSystemCode", "An HVOF system with code {0} already exists in the organization.");

    public static readonly Error SubsystemNotFound =
        Error.NotFound("Equipment.SubsystemNotFound", "The subsystem {0} was not found in the HVOF system.");

    public static readonly Error DuplicateSubsystemAlias =
        Error.Conflict("Equipment.DuplicateSubsystemAlias", "A subsystem with alias {0} already exists in the HVOF system.");

    public static readonly Error DuplicatePartSerialNumber =
        Error.Conflict("Equipment.DuplicatePartSerialNumber", "A part with serial number {0} already exists in the subsystem.");

    public static readonly Error DuplicateControllerNumber =
        Error.Conflict("Equipment.DuplicateControllerNumber", "Controller number {0} already exists in the HVOF system.");

    public static readonly Error ControllerNotFound =
        Error.NotFound("Equipment.ControllerNotFound", "The controller {0} was not found in the HVOF system.");

    public static readonly Error PartNotFound =
        Error.NotFound("Equipment.PartNotFound", "The part {0} was not found in the subsystem.");

    public static readonly Error RecipeNotFound =
        Error.NotFound("Equipment.RecipeNotFound", "The recipe {0} was not found.");

    public static readonly Error DuplicateRecipeNumber =
        Error.Conflict("Equipment.DuplicateRecipeNumber", "A draft recipe with number {0} already exists for the HVOF system.");

    public static readonly Error InvalidRecipeTransition =
        Error.Failure("Equipment.InvalidRecipeTransition", "The recipe {0} cannot change to the requested status.");

    public static Error InvalidRecipeParameters(string reason) =>
        Error.Validation("Equipment.InvalidRecipeParameters", reason);

    public static readonly Error ControllerTagNotFound =
        Error.NotFound("Equipment.ControllerTagNotFound", "The tag {0} was not found in the controller.");

    public static readonly Error DuplicateTagParameter =
        Error.Conflict("Equipment.DuplicateTagParameter", "Another tag of the controller is already confirmed for the parameter {0}.");

    public static Error InvalidTagMapping(string reason) =>
        Error.Failure("Equipment.InvalidTagMapping", reason);

    public static readonly Error HvofSystemHasActiveSession =
        Error.Failure("Equipment.HvofSystemHasActiveSession", "The HVOF system {0} has an active spray session; end it before changing the status.");

    public static readonly Error InvalidHvofSystemStatusTransition =
        Error.Failure("Equipment.InvalidHvofSystemStatusTransition", "The HVOF system {0} is already in the requested status.");

    public static readonly Error DatabaseError =
        Error.Unexpected("Equipment.DatabaseError", "A database error occurred during the equipment operation.");

    public static readonly Error InternalServerError =
        Error.Unexpected("Equipment.InternalServerError", "An unexpected error occurred in Equipment.");
}
