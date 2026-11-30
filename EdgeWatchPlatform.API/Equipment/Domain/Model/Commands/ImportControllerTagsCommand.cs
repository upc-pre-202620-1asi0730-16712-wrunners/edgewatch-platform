namespace EdgeWatchPlatform.API.Equipment.Domain.Model.Commands;

/// <summary>One row of the controller tag file (CSV or JSON parsed by the client).</summary>
public record ControllerTagImportItem(string TagName, string DataType, string? Description);

/// <summary>Imports the tag file of a controller and proposes a mapping for each tag. Tags already imported (same name) are kept.</summary>
public record ImportControllerTagsCommand(int HvofSystemId, int ControllerId, IReadOnlyCollection<ControllerTagImportItem> Tags);
