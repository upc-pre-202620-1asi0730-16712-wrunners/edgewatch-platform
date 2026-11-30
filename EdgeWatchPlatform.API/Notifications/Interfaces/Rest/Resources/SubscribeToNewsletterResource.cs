using System.ComponentModel.DataAnnotations;

namespace EdgeWatchPlatform.API.Notifications.Interfaces.Rest.Resources;

/// <summary>Request body of the landing page newsletter form.</summary>
public record SubscribeToNewsletterResource(
    [Required(ErrorMessage = "RequiredEmail")] [EmailAddress(ErrorMessage = "InvalidEmail")] [MaxLength(254)] string Email,
    [MaxLength(40)] string? Source);
