namespace EdgeWatchPlatform.API.Traceability.Interfaces.REST.Resources;

/// <summary>Representation of a recovered component. Customer and supplier data are filled when the customer is known (consolidated view, US39).</summary>
public record ComponentResource(int Id, string SerialNumber, string PartNumber, string ComponentType, string MachineManufacturer,
    string MachineModel, int CustomerId, int PcrTargetHours, string Status, int? SupplierOrganizationId = null, string? CustomerLegalName = null, string? CustomerRuc = null);
