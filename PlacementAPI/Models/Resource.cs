using System;

namespace PlacementAPI.Models
{
    public class Resource
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = "";
        public string Description { get; set; } = "";
        public string Type { get; set; } = "";
        public string Url { get; set; } = "";
        public string Category { get; set; } = "";
        public bool IsPremium { get; set; } = false;
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
}
