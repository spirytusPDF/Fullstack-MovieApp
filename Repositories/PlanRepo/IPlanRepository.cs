using Domain;

namespace Repositories.PlanRepo
{
    public interface IPlanRepository
    {
        public Task<SubscriptionPlan?> GetOneAsync(int id);
        public Task<List<SubscriptionPlan>> GetPlansAsync();
        public Task<SubscriptionPlan?> GetByTierAsync(PlanTier tier);
        Task<SubscriptionPlan?> GetByStripePriceIdAsync(string priceId);

        public Task<bool> SaveChangesAsync();
    }
}
