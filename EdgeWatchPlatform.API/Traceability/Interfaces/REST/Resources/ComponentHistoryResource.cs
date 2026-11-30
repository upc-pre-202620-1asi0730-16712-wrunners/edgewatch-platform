namespace EdgeWatchPlatform.API.Traceability.Interfaces.REST.Resources;

/// <summary>Everything that happened to a component: its recuperations (with their spray sessions) and its returns from the field (US17).</summary>
public record ComponentHistoryResource(ComponentResource Component, IEnumerable<RecuperationResource> Recuperations, IEnumerable<FieldReturnResource> FieldReturns);
