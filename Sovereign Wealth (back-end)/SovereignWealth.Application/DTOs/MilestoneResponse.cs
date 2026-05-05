using System;

namespace SovereignWealth.Application.DTOs
{
    public record MilestoneResponse(
        Guid Id,
        string Title,
        decimal TargetAmount,
        bool IsAchieved
    );
}