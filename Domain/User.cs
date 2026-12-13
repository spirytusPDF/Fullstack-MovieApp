using Microsoft.AspNetCore.Identity;

namespace Domain
{
    public class User : IdentityUser<Guid>
    {
        public string Login { get; set; }
        public string Surname { get; set; }
        public string? City { get; set; }
        public string? FavouriteGenre { get; set; }
        public List<MovieComment>? MovieComments { get; set; }
        public int? PlanId { get; set; }
        public SubscriptionPlan? Plan { get; set; }
        public DateTime? PlanExpiresAtUtc { get; set; }
        public string? StripeSubscriptionId { get; set; }
        public bool SubscriptionCancelAtPeriodEnd { get; set; }

    }
}
