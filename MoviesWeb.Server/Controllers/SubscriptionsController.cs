using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services;
using System.Security.Claims;

namespace MoviesWeb.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubscriptionsController(PlanService _subscriptionService) : ControllerBase
    {
        [HttpGet("plans")]
        public async Task<IActionResult> GetPlans()
        {
            var plans = await _subscriptionService.GetAllPlansAsync();
            return Ok(plans);
        }

        [Authorize]
        [HttpPost("checkout/{planId:int}")]
        public async Task<IActionResult> CreateCheckoutSession(int planId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var checkoutUrl = await _subscriptionService.CreateCheckoutSessionAsync(userId, planId);
            return Ok(new { url = checkoutUrl });
        }

        [Authorize]
        [HttpPost("cancel")]
        public async Task<IActionResult> CancelSubscription()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            try
            {
                await _subscriptionService.CancelSubscriptionAsync(userId);
                return Ok(new { message = "Subscription will end at the end of the billing period." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [Authorize]
        [HttpPost("continue")]
        public async Task<IActionResult> ContinueSubscription()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            try
            {
                await _subscriptionService.ContinueSubscriptionAsync(userId);
                return Ok(new { message = "Subscription will continue." });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("webhook")]
        public async Task<IActionResult> StripeWebhook()
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
            var stripeSignature = Request.Headers["Stripe-Signature"].ToString();

            try
            {
                await _subscriptionService.HandleWebhookAsync(json, stripeSignature);
                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [Authorize]
        [HttpGet("my")]
        public async Task<IActionResult> GetMySubscription()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var sub = await _subscriptionService.GetUserSubscriptionAsync(userId);
            return Ok(sub);
        }
    }
}
