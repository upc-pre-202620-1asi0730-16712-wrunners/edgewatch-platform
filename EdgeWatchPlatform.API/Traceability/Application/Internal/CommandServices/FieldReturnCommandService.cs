using EdgeWatchPlatform.API.Shared.Application.Patterns;
using EdgeWatchPlatform.API.Shared.Domain.Repositories;
using EdgeWatchPlatform.API.Traceability.Application.Errors;
using EdgeWatchPlatform.API.Traceability.Application.Services;
using EdgeWatchPlatform.API.Traceability.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Traceability.Domain.Model.Commands;
using EdgeWatchPlatform.API.Traceability.Domain.Model.ValueObjects;
using EdgeWatchPlatform.API.Traceability.Domain.Repositories;

namespace EdgeWatchPlatform.API.Traceability.Application.Internal.CommandServices;

public class FieldReturnCommandService(
    IFieldReturnRepository fieldReturnRepository,
    IRecoveredComponentRepository componentRepository,
    ICustomerRepository customerRepository,
    IRecuperationRepository recuperationRepository,
    IUnitOfWork unitOfWork,
    ILogger<FieldReturnCommandService> logger) : IFieldReturnCommandService
{
    public async Task<Result<FieldReturn, RegisterFieldReturnError>> Handle(RegisterFieldReturnCommand command, CancellationToken cancellationToken = default)
    {
        var component = await componentRepository.FindByIdAsync(command.ComponentId, cancellationToken);
        if (component is null) return new Result<FieldReturn, RegisterFieldReturnError>.Failure(RegisterFieldReturnError.ComponentNotFound);
        var customer = await customerRepository.FindByIdAsync(component.CustomerId, cancellationToken);
        if (customer is null) return new Result<FieldReturn, RegisterFieldReturnError>.Failure(RegisterFieldReturnError.ComponentNotFound);
        if (customer.SupplierOrganizationId != command.RegisteredByOrganizationId && customer.LinkedAssetOwnerOrganizationId != command.RegisteredByOrganizationId)
            return new Result<FieldReturn, RegisterFieldReturnError>.Failure(RegisterFieldReturnError.Forbidden);

        // The origin is the latest DELIVERED recuperation of the component (US18 → US40).
        var origin = (await recuperationRepository.FindByComponentIdAsync(component.Id, cancellationToken))
            .Where(r => r.Status == RecuperationStatus.Delivered).OrderByDescending(r => r.CompletedAt).ThenByDescending(r => r.Id).FirstOrDefault();
        if (component.Status != ComponentStatus.InService || origin is null)
            return new Result<FieldReturn, RegisterFieldReturnError>.Failure(RegisterFieldReturnError.ComponentNotDelivered);
        if (command.HourmeterAtReturn < origin.HourmeterAtEntry)
            return new Result<FieldReturn, RegisterFieldReturnError>.Failure(RegisterFieldReturnError.HourmeterBelowDelivery);

        try
        {
            var fieldReturn = new FieldReturn(component, origin, command.RegisteredByUserId, command.RegisteredByOrganizationId, command.HourmeterAtReturn,
                command.ReturnedAt, command.Reason);
            component.MarkReturned();
            componentRepository.Update(component);
            await fieldReturnRepository.AddAsync(fieldReturn, cancellationToken);
            await unitOfWork.CompleteAsync(cancellationToken);
            return new Result<FieldReturn, RegisterFieldReturnError>.Success(fieldReturn);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unexpected error registering the field return of component {ComponentId}", command.ComponentId);
            return new Result<FieldReturn, RegisterFieldReturnError>.Failure(RegisterFieldReturnError.UnexpectedError);
        }
    }
}
