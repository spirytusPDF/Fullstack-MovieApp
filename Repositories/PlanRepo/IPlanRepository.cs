using Domain;
using Repositories.Contexts;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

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
