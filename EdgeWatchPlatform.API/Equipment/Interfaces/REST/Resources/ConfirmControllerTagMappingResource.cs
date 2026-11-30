using System.ComponentModel.DataAnnotations;
using EdgeWatchPlatform.API.Equipment.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Shared.Interfaces.ASP.Validation;

namespace EdgeWatchPlatform.API.Equipment.Interfaces.REST.Resources;

/// <summary>Request body to confirm or correct a tag mapping (role, subsystem and, for analog readings, the parameter).</summary>
public record ConfirmControllerTagMappingResource(
    [Required(ErrorMessage = "RequiredTagRole")] [EnumValue<TagRole>(ErrorMessage = "InvalidTagRole")] string Role,
    [Range(1, int.MaxValue, ErrorMessage = "InvalidSubsystemId")] int? SubsystemId,
    [RegularExpression("^[a-z][a-z0-9_]{2,39}$", ErrorMessage = "InvalidParameterName")] string? Parameter);
