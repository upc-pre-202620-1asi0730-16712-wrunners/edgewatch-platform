using EdgeWatchPlatform.API.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;
using EdgeWatchPlatform.API.Traceability.Application.Services;
using EdgeWatchPlatform.API.Traceability.Domain.Model.Commands;
using EdgeWatchPlatform.API.Traceability.Domain.Model.Queries;
using EdgeWatchPlatform.API.Traceability.Interfaces.Acl;

namespace EdgeWatchPlatform.API.Traceability.Application.Acl;

public class TraceabilityContextFacade(
    IRecuperationQueryService recuperationQueryService,
    IRecuperationCommandService recuperationCommandService,
    IRecoveredComponentQueryService componentQueryService,
    ICustomerQueryService customerQueryService,
    IFieldReturnQueryService fieldReturnQueryService)
    : ITraceabilityContextFacade
{
    public async Task<int> FetchRecuperationSupplierOrganizationId(int recuperationId, CancellationToken cancellationToken = default)
    {
        var recuperation = await recuperationQueryService.Handle(new GetRecuperationByIdQuery(recuperationId), cancellationToken);
        return recuperation?.SupplierOrganizationId ?? 0;
    }

    public async Task<bool> LinkSessionToRecuperation(int recuperationId, int sessionId, CancellationToken cancellationToken = default)
    {
        var result = await recuperationCommandService.Handle(new LinkSessionToRecuperationCommand(recuperationId, sessionId), cancellationToken);
        return result.IsSuccess;
    }

    public async Task<RecuperationSnapshot?> FetchRecuperationSnapshot(int recuperationId, CancellationToken cancellationToken = default)
    {
        var recuperation = await recuperationQueryService.Handle(new GetRecuperationByIdQuery(recuperationId), cancellationToken);
        return recuperation is null
            ? null
            : new RecuperationSnapshot(recuperation.Id, recuperation.SupplierOrganizationId, recuperation.ComponentId, recuperation.WorkOrderNumber.Value,
                recuperation.Status.ToUpperSnakeCase(), recuperation.LinkedSessions.Select(s => s.SessionId).ToList());
    }

    public async Task<IReadOnlyCollection<int>> FetchRecuperationIdsByComponentId(int componentId, CancellationToken cancellationToken = default) =>
        (await recuperationQueryService.Handle(new GetAllRecuperationsByComponentIdQuery(componentId), cancellationToken)).Select(r => r.Id).ToList();

    public async Task<bool> IsComponentVisibleToOrganization(int componentId, int organizationId, CancellationToken cancellationToken = default)
    {
        var component = await componentQueryService.Handle(new GetComponentByIdQuery(componentId), cancellationToken);
        if (component is null) return false;
        var customer = await customerQueryService.Handle(new GetCustomerByIdQuery(component.CustomerId), cancellationToken);
        return customer is not null && (customer.SupplierOrganizationId == organizationId || customer.LinkedAssetOwnerOrganizationId == organizationId);
    }

    public async Task<IReadOnlyCollection<FieldReturnSnapshot>> FetchFieldReturnsVisibleToOrganization(int organizationId, DateOnly? from, DateOnly? to,
        CancellationToken cancellationToken = default)
    {
        var asSupplier = await fieldReturnQueryService.Handle(new GetAllFieldReturnsByPeriodQuery(organizationId, true, from, to), cancellationToken);
        var asOwner = await fieldReturnQueryService.Handle(new GetAllFieldReturnsByPeriodQuery(organizationId, false, from, to), cancellationToken);
        var returns = asSupplier.Concat(asOwner).DistinctBy(r => r.Id).ToList();
        var snapshots = new List<FieldReturnSnapshot>();
        var components = new Dictionary<int, Domain.Model.Aggregates.RecoveredComponent?>();
        foreach (var fieldReturn in returns)
        {
            if (!components.TryGetValue(fieldReturn.ComponentId, out var component))
                components[fieldReturn.ComponentId] = component = await componentQueryService.Handle(new GetComponentByIdQuery(fieldReturn.ComponentId), cancellationToken);
            snapshots.Add(new FieldReturnSnapshot(fieldReturn.Id, fieldReturn.ComponentId, fieldReturn.SupplierOrganizationId, component?.MachineModel ?? string.Empty,
                component?.ComponentType.ToUpperSnakeCase() ?? string.Empty, fieldReturn.Outcome.ToUpperSnakeCase(), fieldReturn.ServiceLifeHours, fieldReturn.ReturnedAt));
        }
        return snapshots;
    }
}
