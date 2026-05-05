namespace SovereignWealth.Application.DTOs
{
    public record AddMilestoneRequest
    {
        public string Title { get; init; } = string.Empty;
        public decimal TargetAmount { get; init; }
    }
}