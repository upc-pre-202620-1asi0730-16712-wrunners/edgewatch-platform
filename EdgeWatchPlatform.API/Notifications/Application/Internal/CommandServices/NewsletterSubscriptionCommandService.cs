using EdgeWatchPlatform.API.Notifications.Application.CommandServices;
using EdgeWatchPlatform.API.Notifications.Application.OutboundServices;
using EdgeWatchPlatform.API.Notifications.Domain.Model;
using EdgeWatchPlatform.API.Notifications.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Notifications.Domain.Model.Commands;
using EdgeWatchPlatform.API.Notifications.Domain.Model.Errors;
using EdgeWatchPlatform.API.Notifications.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Notifications.Domain.Repositories;
using EdgeWatchPlatform.API.Shared.Application.Model;
using EdgeWatchPlatform.API.Shared.Domain.Repositories;

namespace EdgeWatchPlatform.API.Notifications.Application.Internal.CommandServices;

public class NewsletterSubscriptionCommandService(
    INewsletterSubscriptionRepository subscriptionRepository,
    INewsletterAudienceService audienceService,
    IUnitOfWork unitOfWork,
    ILogger<NewsletterSubscriptionCommandService> logger) : INewsletterSubscriptionCommandService
{
    public async Task<Result<NewsletterSubscription>> Handle(SubscribeToNewsletterCommand command, CancellationToken cancellationToken = default)
    {
        var email = command.Email.Trim().ToLowerInvariant();
        var existing = await subscriptionRepository.FindByEmailAsync(email, cancellationToken);
        if (existing is { Status: NewsletterSubscriptionStatus.Subscribed })
            return Result<NewsletterSubscription>.Failure(NotificationsErrors.DuplicateNewsletterSubscription, NotificationsError.DuplicateNewsletterSubscription);

        var subscription = existing ?? new NewsletterSubscription(email, command.Source);
        try
        {
            var (result, memberId) = audienceService.IsConfigured
                ? await audienceService.Subscribe(email, subscription.Source, cancellationToken)
                : (AudienceResult.Unavailable, null);
            switch (result)
            {
                case AudienceResult.Subscribed:
                case AudienceResult.AlreadyPresent:
                    subscription.MarkSubscribed(memberId);
                    break;
                default:
                    subscription.MarkFailed();
                    break;
            }
            if (existing is null) await subscriptionRepository.AddAsync(subscription, cancellationToken);
            else subscriptionRepository.Update(subscription);
            await unitOfWork.CompleteAsync(cancellationToken);

            return result switch
            {
                AudienceResult.Subscribed or AudienceResult.AlreadyPresent => Result<NewsletterSubscription>.Success(subscription),
                AudienceResult.Rejected => Result<NewsletterSubscription>.Failure(NotificationsErrors.NewsletterSubscriptionRejected, NotificationsError.NewsletterSubscriptionRejected),
                _ => Result<NewsletterSubscription>.Failure(NotificationsErrors.NewsletterServiceUnavailable, NotificationsError.NewsletterServiceUnavailable)
            };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error subscribing {Email} to the newsletter", email);
            return Result<NewsletterSubscription>.Failure(NotificationsErrors.InternalServerError, NotificationsError.InternalServerError);
        }
    }
}
