using System;

namespace PlacementAPI.Models
{
    public class PremiumFeatureAccess
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public int ExperiencesViewedCount { get; set; } = 0;
        public DateTime LastResetDate { get; set; } = DateTime.UtcNow;
    }
}
