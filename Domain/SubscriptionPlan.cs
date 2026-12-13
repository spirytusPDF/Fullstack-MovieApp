using System;
using System.Collections.Generic;
using System.Text;

namespace Domain
{
    public class SubscriptionPlan
    {
        public int Id { get; set; }
        public string Name { get; set; } 
        
        public double? Price { get; set; }
        public string? PriceId { get; set; }

        public PlanTier TierLevel { get; set; } = PlanTier.Free;
    }
}
