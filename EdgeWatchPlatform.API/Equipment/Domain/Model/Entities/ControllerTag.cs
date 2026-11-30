using EdgeWatchPlatform.API.Equipment.Domain.Model.ValueObjects;

namespace EdgeWatchPlatform.API.Equipment.Domain.Model.Entities;

/// <summary>
///     A tag of the controller's tag file (PLC address). The import proposes a role, a subsystem and a parameter from the tag name;
///     the maintenance supervisor confirms or corrects the proposal.
/// </summary>
public class ControllerTag
{
    protected ControllerTag()
    {
        TagName = string.Empty;
        DataType = string.Empty;
        Description = string.Empty;
    }

    public ControllerTag(string tagName, string dataType, string? description, TagRole proposedRole, SubsystemType? proposedSubsystemType,
        string? proposedParameter) : this()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(tagName);
        TagName = tagName.Trim();
        DataType = string.IsNullOrWhiteSpace(dataType) ? "REAL" : dataType.Trim().ToUpperInvariant();
        Description = description?.Trim() ?? string.Empty;
        Role = proposedRole;
        ProposedSubsystemType = proposedSubsystemType;
        Parameter = proposedParameter;
        MappingStatus = TagMappingStatus.Proposed;
    }

    public int Id { get; private set; }
    public int ControllerId { get; private set; }
    public string TagName { get; private set; }
    public string DataType { get; private set; }
    public string Description { get; private set; }
    public TagRole Role { get; private set; }
    public SubsystemType? ProposedSubsystemType { get; private set; }
    public int? SubsystemId { get; private set; }
    public string? Parameter { get; private set; }
    public TagMappingStatus MappingStatus { get; private set; }
    public DateTimeOffset? ConfirmedAt { get; private set; }

    public bool IsConfirmed => MappingStatus == TagMappingStatus.Confirmed;

    /// <summary>Confirms (or corrects) the mapping. Analog readings and fault indicators point to a subsystem; analog readings also name the parameter.</summary>
    public void ConfirmMapping(TagRole role, int? subsystemId, string? parameter)
    {
        Role = role;
        SubsystemId = role is TagRole.AnalogReading or TagRole.FaultIndicator ? subsystemId : null;
        Parameter = role == TagRole.AnalogReading ? parameter?.Trim() : null;
        MappingStatus = TagMappingStatus.Confirmed;
        ConfirmedAt = DateTimeOffset.UtcNow;
    }

    /// <summary>Proposes a role, a subsystem type and a parameter from the tag name and data type (keyword heuristics, US10).</summary>
    public static ControllerTag Propose(string tagName, string? dataType, string? description)
    {
        var name = tagName.ToUpperInvariant();
        var type = (dataType ?? string.Empty).ToUpperInvariant();
        var role = ProposeRole(name, type);
        var subsystemType = ProposeSubsystemType(name);
        var parameter = role == TagRole.AnalogReading ? ProposeParameter(name) : null;
        return new ControllerTag(tagName, dataType ?? "REAL", description, role, subsystemType, parameter);
    }

    private static TagRole ProposeRole(string name, string type)
    {
        if (ContainsAny(name, "RECIPE", "RCP")) return TagRole.RecipeNumber;
        if (ContainsAny(name, "SPRAY_ON", "SPRAYON", "SPRAY_ACTIVE", "SPRAYING", "GUN_ON")) return TagRole.SprayActive;
        if (ContainsAny(name, "ALARM", "ALM", "FAULT", "FLT", "TRIP", "FAIL", "ERROR")) return TagRole.FaultIndicator;
        return type == "BOOL" ? TagRole.Ignored : TagRole.AnalogReading;
    }

    private static SubsystemType? ProposeSubsystemType(string name)
    {
        if (ContainsAny(name, "FDR", "FEEDER", "FEED", "POWDER", "HOPPER", "CARRIER")) return SubsystemType.PowderFeeder;
        if (ContainsAny(name, "GUN", "BARREL", "NOZZLE", "COMB")) return SubsystemType.SprayGun;
        if (ContainsAny(name, "COOL", "CHILL", "WATER", "H2O")) return SubsystemType.CoolingUnit;
        if (ContainsAny(name, "DUST", "COLLECT", "FILTER", "EXHAUST")) return SubsystemType.DustCollector;
        if (ContainsAny(name, "ROBOT", "AXIS", "MANIP", "SPINDLE", "TURNTABLE", "TRAVERSE")) return SubsystemType.Manipulator;
        if (ContainsAny(name, "GAS", "O2", "OXY", "FUEL", "KERO", "H2", "N2", "AIR", "FLOW", "PRESS")) return SubsystemType.GasConsole;
        return null;
    }

    private static string? ProposeParameter(string name)
    {
        if (ContainsAny(name, "O2", "OXY")) return ContainsAny(name, "PRESS") ? "oxygen_pressure" : "oxygen_flow";
        if (ContainsAny(name, "FUEL", "KERO", "H2")) return ContainsAny(name, "PRESS") ? "fuel_gas_pressure" : "fuel_gas_flow";
        if (ContainsAny(name, "CARRIER", "N2")) return "carrier_gas_flow";
        if (ContainsAny(name, "FEED", "FDR", "POWDER")) return "powder_feed_rate";
        if (ContainsAny(name, "COOL", "WATER", "H2O")) return ContainsAny(name, "TEMP") ? "cooling_water_temperature" : "cooling_water_flow";
        if (ContainsAny(name, "AIR")) return "air_flow";
        if (ContainsAny(name, "PRESS")) return "chamber_pressure";
        if (ContainsAny(name, "TEMP")) return "barrel_temperature";
        if (ContainsAny(name, "SPEED", "RPM")) return "spindle_speed";
        if (ContainsAny(name, "DIST", "STANDOFF")) return "standoff_distance";
        return null;
    }

    private static bool ContainsAny(string value, params string[] keywords) => keywords.Any(value.Contains);
}
