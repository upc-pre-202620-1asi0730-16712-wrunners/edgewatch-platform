using System.Net.Mime;
using EdgeWatchPlatform.API.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using EdgeWatchPlatform.API.Shared.Interfaces.ASP.Configuration;
using EdgeWatchPlatform.API.Shared.Interfaces.ASP.Localization;
using EdgeWatchPlatform.API.Traceability.Application.Services;
using EdgeWatchPlatform.API.Traceability.Domain.Model.Queries;
using EdgeWatchPlatform.API.Traceability.Interfaces.REST.Resources;
using EdgeWatchPlatform.API.Traceability.Interfaces.REST.Transform;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace EdgeWatchPlatform.API.Traceability.Interfaces.REST;

/// <summary>Recovered components of a customer (nested resource).</summary>
[Authorize]
[ApiController]
[Route("api/v1/customers/{customerId:int}/components")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Customers")]
public class CustomerComponentsController(
    ICustomerQueryService customerQueryService,
    IRecoveredComponentQueryService componentQueryService,
    IStringLocalizer<SharedResource> localizer) : ControllerBase
{
    /// <summary>Lists the recovered components of a customer.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<ComponentResource>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllComponentsByCustomerId(int customerId, CancellationToken cancellationToken)
    {
        if (await customerQueryService.Handle(new GetCustomerByIdQuery(customerId), cancellationToken) is null)
            return LocalizedProblemDetails.Create(localizer, StatusCodes.Status404NotFound, "NotFoundTitle", "CustomerNotFound", Request.Path);
        var components = await componentQueryService.Handle(new GetAllComponentsByCustomerIdQuery(customerId), cancellationToken);
        return Ok(components.Select(ComponentResourceFromEntityAssembler.ToResourceFromEntity));
    }
}
