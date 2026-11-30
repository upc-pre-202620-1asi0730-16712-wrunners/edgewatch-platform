using System.Net.Mime;
using EdgeWatchPlatform.API.Iam.Infrastructure.Pipeline.Middleware.Attributes;
using EdgeWatchPlatform.API.Notifications.Application.CommandServices;
using EdgeWatchPlatform.API.Notifications.Domain.Model.Commands;
using EdgeWatchPlatform.API.Notifications.Interfaces.Rest.Resources;
using EdgeWatchPlatform.API.Notifications.Interfaces.Rest.Transform;
using EdgeWatchPlatform.API.Shared.Interfaces.Rest.ProblemDetails;
using Microsoft.AspNetCore.Mvc;

namespace EdgeWatchPlatform.API.Notifications.Interfaces.Rest;

/// <summary>Newsletter subscriptions from the landing page (US49, TS18). Anonymous.</summary>
[ApiController]
[Route("api/v1/newsletter/subscriptions")]
[Produces(MediaTypeNames.Application.Json)]
[Tags("Newsletter")]
public class NewsletterSubscriptionsController(INewsletterSubscriptionCommandService commandService, ProblemDetailsFactory problemDetailsFactory) : ControllerBase
{
    /// <summary>Registers an e-mail in the WebRunners newsletter audience (Mailchimp). 503 when Mailchimp is not configured.</summary>
    [HttpPost]
    [AllowAnonymous]
    [EndpointSummary("Subscribe an e-mail to the newsletter")]
    [ProducesResponseType(typeof(NewsletterSubscriptionResource), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Subscribe([FromBody] SubscribeToNewsletterResource resource, CancellationToken cancellationToken)
    {
        var result = await commandService.Handle(new SubscribeToNewsletterCommand(resource.Email, resource.Source), cancellationToken);
        return NotificationsActionResultAssembler.ToActionResultFromResult(this, result, problemDetailsFactory,
            subscription => Created("/api/v1/newsletter/subscriptions", NewsletterSubscriptionResourceFromEntityAssembler.ToResourceFromEntity(subscription)),
            resource.Email);
    }
}
