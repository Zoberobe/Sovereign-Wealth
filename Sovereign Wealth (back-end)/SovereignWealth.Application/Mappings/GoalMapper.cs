using SovereignWealth.Application.DTOs;
using SovereignWealth.Domain.Entities;
using System.Linq;

namespace SovereignWealth.Application.Mappings
{
    public static class GoalMapper
    {
        public static GoalResponse ToResponse(this FinancialGoal goal)
        {
            return new GoalResponse(
                goal.Id,
                goal.Title,
                goal.TargetAmount.Amount,
                goal.CurrentAmount.Amount,
                goal.TargetAmount.Currency,
                goal.TargetDate,
                goal.CalculateRequiredMonthlySavings(), 
                goal.Milestones.Select(m => new MilestoneResponse(
                    m.Id,
                    m.Title,
                    m.TargetAmount.Amount,
                    m.IsAchieved)).ToList()
            );
        }
    }
}