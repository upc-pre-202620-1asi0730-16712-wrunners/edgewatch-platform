using System.Net.Mime;
using EdgeWatchPlatform.API.Equipment.Application.Services;
using EdgeWatchPlatform.API.Equipment.Domain.Model;
using EdgeWatchPlatform.API.Equipment.Domain.Model.Errors;
using EdgeWatchPlatform.API.Equipment.Domain.Model.Queries;
using EdgeWatchPlatform.API.Equipment.Interfaces.REST.Resources;
using EdgeWatchPlatform.API.Equipment.Interfaces.REST.Transform;
using EdgeWatchPlatform.API.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using EdgeWatchPlatform.API.Shared.Interfaces.Rest.ProblemDetails;
using Microsoft.AspNetCore.Mvc;

namespace EdgeWatchPlatform.API.Equipment.Interfaces.REST;

/// <summary>Recipes of an HVOF system (nested resource).</summary>
[Authorize]
[ApiController]
[Route("api/v1/hvof-systems/{hvofSystemId:int}/recipes")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("HVOF Systems")]
public class HvofSystemRecipesController(
    IHvofSystemQueryService hvofSystemQueryService,
    IRecipeQueryService recipeQueryService,
    ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    /// <summary>Lists the recipes of an HVOF system.</summary>
    [HttpGet]
    [EndpointSummary("Get the recipes of an HVOF system")]
    [ProducesResponseType(typeof(IEnumerable<RecipeResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllRecipesByHvofSystemId(int hvofSystemId, CancellationToken cancellationToken)
    {
        if (await hvofSystemQueryService.Handle(new GetHvofSystemByIdQuery(hvofSystemId), cancellationToken) is null)
            return EquipmentActionResultAssembler.ToActionResultFromError(this, EquipmentError.HvofSystemNotFound, EquipmentErrors.HvofSystemNotFound, problemDetailsFactory, hvofSystemId);
        var recipes = await recipeQueryService.Handle(new GetAllRecipesByHvofSystemIdQuery(hvofSystemId), cancellationToken);
        return Ok(recipes.Select(RecipeResourceFromEntityAssembler.ToResourceFromEntity));
    }
}
