using SovereignWealth.Domain.ValueObjects;
using System;

namespace SovereignWealth.Domain.Entities
{
    public class Milestone
    {
        public Guid Id { get; private set; }
        public string Title { get; private set; }
        public Money TargetAmount { get; private set; }
        public bool IsAchieved { get; private set; }

        protected Milestone()
        {
            Title = null!;
            TargetAmount = null!;
        }

        public Milestone(string title, Money targetAmount)
        {
            Id = Guid.NewGuid();
            Title = title;
            TargetAmount = targetAmount;
            IsAchieved = false;
        }

        public void MarkAsAchieved()
        {
            IsAchieved = true;
        }
    }
}