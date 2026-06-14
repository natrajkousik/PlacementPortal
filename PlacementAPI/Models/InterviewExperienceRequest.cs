namespace PlacementAPI.Models
{
    public record InterviewExperienceRequest(
        string Company,
        string Role,
        string Difficulty,
        string Description,
        decimal? Salary,
        bool IsPremium);
}