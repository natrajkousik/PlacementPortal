namespace PlacementAPI.Models
{
    public record GuidelineRequest(
        string Title,
        string Content,
        string Category,
        bool IsPremium);
}