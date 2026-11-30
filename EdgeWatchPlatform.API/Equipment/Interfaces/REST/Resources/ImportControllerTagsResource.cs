using System.ComponentModel.DataAnnotations;

namespace EdgeWatchPlatform.API.Equipment.Interfaces.REST.Resources;

/// <summary>One tag of the controller tag file, as parsed by the client from CSV or JSON.</summary>
public record ControllerTagImportItemResource(
    [Required(ErrorMessage = "RequiredTagName")] [MaxLength(120)] string TagName,
    [MaxLength(20)] string? DataType,
    [MaxLength(200)] string? Description);

/// <summary>Request body to import the tags of a controller.</summary>
public record ImportControllerTagsResource(
    [Required(ErrorMessage = "RequiredTags")] [MinLength(1, ErrorMessage = "RequiredTags")] IReadOnlyCollection<ControllerTagImportItemResource> Tags);
