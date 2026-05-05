using System;
using System.Collections.Generic;

namespace SovereignWealth.Application.DTOs
{
    public record GoalResponse(
        Guid Id,
        string Title,
        decimal TargetAmount,
        decimal CurrentAmount,
        string Currency,
        DateTime TargetDate,
        decimal RequiredMonthlySavings, 
        IEnumerable<MilestoneResponse> Milestones 
    );
}