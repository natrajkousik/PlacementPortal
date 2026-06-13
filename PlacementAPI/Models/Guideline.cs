using System;

namespace PlacementAPI.Models
{
    public class Guideline
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = "";
        public string Content { get; set; } = "";
        public string Category { get; set; } = "";
        public bool IsPremium { get; set; } = false;
    }
}
