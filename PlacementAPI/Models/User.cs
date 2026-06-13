using System;
using System.Collections.Generic;

namespace PlacementAPI.Models
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Email { get; set; } = null!;
        public string PasswordHash { get; set; } = null!;
        public string Name { get; set; } = "";
        public bool IsAdmin { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public List<InterviewExperience> Experiences { get; set; } = new();
        public List<Question> Questions { get; set; } = new();
    }
}
