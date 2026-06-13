using System;

namespace PlacementAPI.Models
{
    public class Bookmark
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public Guid? ResourceId { get; set; }
        public Guid? ExperienceId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
