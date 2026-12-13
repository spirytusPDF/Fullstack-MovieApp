using Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Repositories.PlanRepo;
using Services.DTOs.PLans;
using Stripe;
using Stripe.Checkout;

namespace Services
{
    public class PlanService(IPlanRepository _planRepository, UserManager<User> _userManager,
        IConfiguration _configuration, ILogger<TmdbService> _logger)
    {
        public async Task<UserSubscriptionDto> GetUserSubscriptionAsync(string userId)
        {
            var user = await _userManager.Users
                .Include(u => u.Plan)
                .FirstOrDefaultAsync(u => u.Id.ToString() == userId)
                ?? throw new Exception("User not found");

            if (user.Plan?.TierLevel > Domain.PlanTier.Free &&
                user.PlanExpiresAtUtc.HasValue &&
                user.PlanExpiresAtUtc < DateTime.UtcNow)
            {
                _logger.LogInformation($"Subscription plan of user {user.Login} just got rolled to free");
                var freePlan = await _planRepository.GetByTierAsync(Domain.PlanTier.Free);
                user.PlanId = freePlan!.Id;
                user.Plan = freePlan;
                user.PlanExpiresAtUtc = null;
                user.StripeSubscriptionId = null;
                user.SubscriptionCancelAtPeriodEnd = false;
                var updateResult = await _userManager.UpdateAsync(user);
                if (!updateResult.Succeeded)
                {
                    _logger.LogWarning($"Could not update the expired subscription.");
                    throw new InvalidOperationException("Could not update the expired subscription.");
                }
                    
            }

            return new UserSubscriptionDto()
            {
                PlanName = user.Plan?.Name ?? "Free",
                TierLevel = user.Plan?.TierLevel ?? Domain.PlanTier.Free,
                ExpiresAtUtc = user.PlanExpiresAtUtc,
                IsActive = user.Plan?.TierLevel == Domain.PlanTier.Free || user.PlanExpiresAtUtc > DateTime.UtcNow,
                CancelAtPeriodEnd = user.SubscriptionCancelAtPeriodEnd
            };
        }
        public async Task<List<SubscriptionPlan>> GetAllPlansAsync()
        {
            return await _planRepository.GetPlansAsync();
        }
        public async Task<string> CreateCheckoutSessionAsync(string userId, int planId)
        {
            var user = await _userManager.FindByIdAsync(userId)
                ?? throw new Exception("User not found");

            var plan = await _planRepository.GetOneAsync(planId)
                ?? throw new Exception("Plan not found");

            if (string.IsNullOrEmpty(plan.PriceId))
                throw new Exception("This plan cannot be purchased");

            var frontendUrl = (_configuration["Frontend:Url"] ?? "https://localhost:58905").TrimEnd('/');

            var options = new SessionCreateOptions
            {
                Mode = "subscription",
                CustomerEmail = user.Email,
                SuccessUrl = $"{frontendUrl}/subscription?checkout=success",
                CancelUrl = $"{frontendUrl}/subscription?checkout=cancelled",
                LineItems =
                [
                    new SessionLineItemOptions
                    {
                        Price = plan.PriceId,
                        Quantity = 1
                    }
                ],

                Metadata = new Dictionary<string, string>
                {
                    { "userId", user.Id.ToString() },
                    { "planId", plan.Id.ToString() }
                }
            };

            var service = new SessionService();
            Session session = await service.CreateAsync(options);

            return session.Url;
        }

        public async Task HandleWebhookAsync(string json, string stripeSignature)
        {
            var webhookSecret = _configuration["Stripe:WebhookSecret"];

            var stripeEvent = EventUtility.ConstructEvent(
                json,
                stripeSignature,
                webhookSecret,
                throwOnApiVersionMismatch: false
            );

            if (stripeEvent.Type == EventTypes.CheckoutSessionCompleted)
            {
                var session = stripeEvent.Data.Object as Session;
                if (session?.Metadata != null &&
                    session.Metadata.TryGetValue("userId", out var userId) &&
                    session.Metadata.TryGetValue("planId", out var planIdStr) &&
                    int.TryParse(planIdStr, out var planId))
                {
                    var user = await _userManager.FindByIdAsync(userId);
                    if (user != null)
                    {
                        var baseDate = (user.PlanExpiresAtUtc.HasValue && user.PlanExpiresAtUtc > DateTime.UtcNow)
                        ? user.PlanExpiresAtUtc.Value
                        : DateTime.UtcNow;

                        user.PlanId = planId;
                        user.PlanExpiresAtUtc = baseDate.AddMonths(1);
                        user.StripeSubscriptionId = session.SubscriptionId;
                        user.SubscriptionCancelAtPeriodEnd = false;
                        await _userManager.UpdateAsync(user);
                    }
                }
            }
        }

        public async Task CancelSubscriptionAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId)
                ?? throw new Exception("User not found");

            if (string.IsNullOrEmpty(user.StripeSubscriptionId) ||
                user.PlanId is null ||
                user.SubscriptionCancelAtPeriodEnd)
            {
                _logger.LogWarning($"There is no active subscription to cancel for {user.Login}.");
                throw new InvalidOperationException("There is no active subscription to cancel.");
            }
               

            var stripeSubService = new Stripe.SubscriptionService();
            var subscription = await stripeSubService.UpdateAsync(user.StripeSubscriptionId, new SubscriptionUpdateOptions
            {
                CancelAtPeriodEnd = true
            });
            user.PlanExpiresAtUtc = subscription.Items?.Data?.FirstOrDefault()?.CurrentPeriodEnd
                ?? user.PlanExpiresAtUtc;
            user.SubscriptionCancelAtPeriodEnd = true;
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                _logger.LogWarning($"Could not update the subscription cancellation.");
                throw new InvalidOperationException("Could not update the subscription cancellation.");
            }
                
        }

        public async Task ContinueSubscriptionAsync(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId)
                ?? throw new Exception("User not found");

            if (string.IsNullOrEmpty(user.StripeSubscriptionId) ||
                user.PlanId is null ||
                !user.SubscriptionCancelAtPeriodEnd)
            {
                _logger.LogWarning($"There is no cancelled subscription to contrinue for {user.Login}.");
                throw new InvalidOperationException("There is no cancelled subscription to continue.");
            }
               

            var stripeSubService = new Stripe.SubscriptionService();
            var subscription = await stripeSubService.UpdateAsync(user.StripeSubscriptionId, new SubscriptionUpdateOptions
            {
                CancelAtPeriodEnd = false
            });
            user.PlanExpiresAtUtc = subscription.Items?.Data?.FirstOrDefault()?.CurrentPeriodEnd
                ?? user.PlanExpiresAtUtc;
            user.SubscriptionCancelAtPeriodEnd = false;
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                _logger.LogWarning($"Could not update the subscription cancellation.");
                throw new InvalidOperationException("Could not update the subscription cancellation.");
            }
        }
    }
}
