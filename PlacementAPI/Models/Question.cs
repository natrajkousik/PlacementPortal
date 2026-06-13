using System;
using System.Collections.Generic;

namespace PlacementAPI.Models
{
    public class Question
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid UserId { get; set; }
        public User? User { get; set; }
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public List<Answer> Answers { get; set; } = new();
    }
}
