using Domain;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTOs.PLans
{
    public class UserSubscriptionDto
    {
        public string PlanName { get; set; }
        public PlanTier TierLevel { get; set; }
        public DateTime? ExpiresAtUtc { get; set; }
        public bool IsActive { get; set; }
        public bool CancelAtPeriodEnd { get; set; }
    }
}
