using EFitness.Application.Modules.Memberships.Subscriptions.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace EFitness.API.Controllers;

[ApiController]
[Route("api/webhooks")]
[AllowAnonymous]
public sealed class StripeWebhookController(IStripeWebhookService webhookService) : ControllerBase
{
    [HttpPost("stripe")]
    public async Task<IActionResult> HandleStripeWebhook(CancellationToken ct)
    {
        try
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
            var signatureHeader = HttpContext.Request.Headers["Stripe-Signature"];

            var success = await webhookService.ProcessWebhookAsync(json, signatureHeader, ct);
            
            return success ? Ok() : BadRequest("Webhook processing failed");
        }
        catch (Exception ex)
        {
            return BadRequest($"Webhook error: {ex.Message}");
        }
    }
}
