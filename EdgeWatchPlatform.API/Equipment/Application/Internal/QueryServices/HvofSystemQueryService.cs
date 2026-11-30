using EdgeWatchPlatform.API.Equipment.Application.Services;
using EdgeWatchPlatform.API.Equipment.Domain.Model.Aggregates;
using EdgeWatchPlatform.API.Equipment.Domain.Model.Entities;
using EdgeWatchPlatform.API.Equipment.Domain.Model.Queries;
using EdgeWatchPlatform.API.Equipment.Domain.Repositories;

namespace EdgeWatchPlatform.API.Equipment.Application.Internal.QueryServices;

public class HvofSystemQueryService(IHvofSystemRepository hvofSystemRepository) : IHvofSystemQueryService
{
    public async Task<HvofSystem?> Handle(GetHvofSystemByIdQuery query, CancellationToken cancellationToken = default) =>
        await hvofSystemRepository.FindByIdAsync(query.Id, cancellationToken);

    public async Task<IEnumerable<HvofSystem>> Handle(GetAllHvofSystemsByOrganizationIdQuery query, CancellationToken cancellationToken = default) =>
        await hvofSystemRepository.FindByOrganizationIdAsync(query.OrganizationId, cancellationToken);

    public async Task<IEnumerable<HvofSubsystem>?> Handle(GetAllSubsystemsByHvofSystemIdQuery query, CancellationToken cancellationToken = default) =>
        (await hvofSystemRepository.FindByIdWithCompositionAsync(query.HvofSystemId, cancellationToken))?.Subsystems;

    public async Task<IEnumerable<Controller>?> Handle(GetAllControllersByHvofSystemIdQuery query, CancellationToken cancellationToken = default) =>
        (await hvofSystemRepository.FindByIdWithCompositionAsync(query.HvofSystemId, cancellationToken))?.Controllers;

    public async Task<IEnumerable<ControllerTag>?> Handle(GetAllTagsByControllerIdQuery query, CancellationToken cancellationToken = default)
    {
        var system = await hvofSystemRepository.FindByIdWithCompositionAsync(query.HvofSystemId, cancellationToken);
        return system?.FindControllerById(query.ControllerId)?.Tags;
    }
}
