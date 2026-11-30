using System.ComponentModel.DataAnnotations;

namespace EdgeWatchPlatform.API.Traceability.Interfaces.REST.Resources;

/// <summary>Request body to register the return of a delivered component from the field.</summary>
public record RegisterFieldReturnResource(
    [Range(0, int.MaxValue, ErrorMessage = "InvalidHourmeter")] int HourmeterAtReturn,
    [Required(ErrorMessage = "RequiredReturnedAt")] DateOnly ReturnedAt,
    [Required(ErrorMessage = "RequiredReason")] [MaxLength(300)] string Reason);
