using Domain;
using Microsoft.EntityFrameworkCore;
using Repositories.Contexts;
using System;
using System.Collections.Generic;
using System.Text;
using System.Timers;

namespace Repositories.PlanRepo
{
    public class PlanRepository(AppDbContext _context) : IPlanRepository
    {
        public async Task<SubscriptionPlan?> GetByStripePriceIdAsync(string priceId)
        {
           return await _context.SubscriptionPlans.FirstOrDefaultAsync(s=>s.PriceId == priceId);
        }

        public async Task<SubscriptionPlan?> GetByTierAsync(PlanTier tier)
        {
            return await _context.SubscriptionPlans.FirstOrDefaultAsync(s => s.TierLevel == tier);
        }

        public async Task<SubscriptionPlan?> GetOneAsync(int id)
        {
            return await _context.SubscriptionPlans.FirstOrDefaultAsync(s => s.Id == id);
        }

        public async Task<List<SubscriptionPlan>> GetPlansAsync()
        {
            return await _context.SubscriptionPlans.OrderBy(s => s.TierLevel).ToListAsync();
        }

        public async Task<bool> SaveChangesAsync()
        {
            var changes = await _context.SaveChangesAsync();
            return changes > 0 ? true : false;
        }
    }
}
