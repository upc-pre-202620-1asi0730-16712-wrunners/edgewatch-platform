using EdgeWatchPlatform.API.Billing.Application.CommandServices;
using EdgeWatchPlatform.API.Billing.Application.Internal.OutboundServices.Acl;
using EdgeWatchPlatform.API.Billing.Domain.Model;
using EdgeWatchPlatform.API.Billing.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Billing.Domain.Model.Commands;
using EdgeWatchPlatform.API.Billing.Domain.Model.Errors;
using EdgeWatchPlatform.API.Billing.Domain.Repositories;
using EdgeWatchPlatform.API.Shared.Application.Model;
using EdgeWatchPlatform.API.Shared.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace EdgeWatchPlatform.API.Billing.Application.Internal.CommandServices;

public class SubscriptionCommandService(
    ISubscriptionRepository subscriptionRepository,
    IPlanRepository planRepository,
    ExternalIamService externalIamService,
    IUnitOfWork unitOfWork,
    ILogger<SubscriptionCommandService> logger) : ISubscriptionCommandService
{
    public async Task<Result<Subscription>> Handle(SelectPlanCommand command, CancellationToken cancellationToken = default)
    {
        var plan = await planRepository.FindByIdAsync(command.PlanId, cancellationToken);
        if (plan is null) return Result<Subscription>.Failure(BillingErrors.PlanNotFound, BillingError.PlanNotFound);

        var organizationType = await externalIamService.FetchOrganizationType(command.OrganizationId, cancellationToken);
        if (organizationType is null) return Result<Subscription>.Failure(BillingErrors.OrganizationNotFound, BillingError.OrganizationNotFound);
        if (!plan.IsCompatibleWith(organizationType))
            return Result<Subscription>.Failure(BillingErrors.PlanNotCompatibleWithOrganization, BillingError.PlanNotCompatibleWithOrganization);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var current = await subscriptionRepository.FindActiveByOrganizationIdAsync(command.OrganizationId, cancellationToken);
        if (current is not null && !current.TryExpire(today) && current.PlanId == plan.Id)
            return Result<Subscription>.Failure(BillingErrors.PlanAlreadyActive, BillingError.PlanAlreadyActive);

        try
        {
            if (current is not null && current.TryCancel()) subscriptionRepository.Update(current);
            var subscription = new Subscription(command.OrganizationId, plan, today);
            await subscriptionRepository.AddAsync(subscription, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            return Result<Subscription>.Success(subscription);
        }
        catch (DbUpdateException ex)
        {
            logger.LogError(ex, "Database error subscribing organization {OrganizationId} to plan {PlanId}", command.OrganizationId, command.PlanId);
            return Result<Subscription>.Failure(BillingErrors.DatabaseError, BillingError.DatabaseError);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error subscribing organization {OrganizationId} to plan {PlanId}", command.OrganizationId, command.PlanId);
            return Result<Subscription>.Failure(BillingErrors.InternalServerError, BillingError.InternalServerError);
        }
    }
}
