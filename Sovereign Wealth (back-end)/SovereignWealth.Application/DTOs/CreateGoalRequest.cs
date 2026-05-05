namespace SovereignWealth.Application.DTOs
{
    public record CreateGoalRequest(
        string Title,
        decimal TargetAmount,
        string Currency,
        DateTime TargetDate,
        int Category); 
}