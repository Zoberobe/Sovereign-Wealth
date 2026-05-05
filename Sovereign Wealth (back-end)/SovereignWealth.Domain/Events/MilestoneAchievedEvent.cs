using System;

namespace SovereignWealth.Domain.Events
{
    public record MilestoneAchievedEvent(Guid GoalId, string MilestoneTitle) : IDomainEvent;
}