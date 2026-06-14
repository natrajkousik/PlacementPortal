namespace PlacementAPI.Models
{
    public record ResourceRequest(
        string Title,
        string Description,
        string Type,
        string Url,
        string Category,
        bool IsPremium);
}