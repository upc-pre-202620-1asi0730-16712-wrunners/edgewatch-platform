using EdgeWatchPlatform.API.Equipment.Domain.Model.Commands;
using EdgeWatchPlatform.API.Equipment.Interfaces.REST.Resources;

namespace EdgeWatchPlatform.API.Equipment.Interfaces.REST.Transform;

public static class ImportControllerTagsCommandFromResourceAssembler
{
    public static ImportControllerTagsCommand ToCommandFromResource(int hvofSystemId, int controllerId, ImportControllerTagsResource resource) =>
        new(hvofSystemId, controllerId, resource.Tags.Select(t => new ControllerTagImportItem(t.TagName, t.DataType ?? "REAL", t.Description)).ToList());
}
