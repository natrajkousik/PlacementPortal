using System;

namespace PlacementAPI.Models
{
    public class Answer
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid QuestionId { get; set; }
        public Question? Question { get; set; }
        public Guid UserId { get; set; }
        public string Content { get; set; } = "";
        public bool IsAccepted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
