using System;

namespace PlacementAPI.Models
{
    public class InterviewExperience
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public User? User { get; set; }
        public string Company { get; set; } = "";
        public string Role { get; set; } = "";
        public string Difficulty { get; set; } = "";
        public string Description { get; set; } = "";
        public decimal? Salary { get; set; }
        public bool IsPremium { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
