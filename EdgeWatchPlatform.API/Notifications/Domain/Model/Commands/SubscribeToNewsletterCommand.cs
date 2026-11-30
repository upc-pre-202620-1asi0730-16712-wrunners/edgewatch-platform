namespace EdgeWatchPlatform.API.Notifications.Domain.Model.Commands;

public record SubscribeToNewsletterCommand(string Email, string? Source);
