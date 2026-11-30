namespace EdgeWatchPlatform.API.Traceability.Domain.Model.Commands;

/// <summary>Registers the return of a delivered component from the field. The signed-in user's organization must be the supplier or the linked asset owner.</summary>
public record RegisterFieldReturnCommand(int ComponentId, int RegisteredByUserId, int RegisteredByOrganizationId, int HourmeterAtReturn, DateOnly ReturnedAt, string Reason);
