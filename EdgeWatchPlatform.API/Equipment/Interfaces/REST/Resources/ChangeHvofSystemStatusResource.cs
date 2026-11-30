using System.ComponentModel.DataAnnotations;
using EdgeWatchPlatform.API.Equipment.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Shared.Interfaces.ASP.Validation;

namespace EdgeWatchPlatform.API.Equipment.Interfaces.REST.Resources;

/// <summary>Request body to change the availability of an HVOF system (ACTIVE, MAINTENANCE, OUT_OF_SERVICE).</summary>
public record ChangeHvofSystemStatusResource(
    [Required(ErrorMessage = "RequiredStatus")] [EnumValue<HvofSystemStatus>(ErrorMessage = "InvalidHvofSystemStatus")] string Status);
