using SovereignWealth.Domain.Enums;
using SovereignWealth.Domain.Events;
using SovereignWealth.Domain.Exceptions;
using SovereignWealth.Domain.ValueObjects;

namespace SovereignWealth.Domain.Entities
{
    public class FinancialGoal
    {
        public Guid Id { get; private set; }
        public Guid UserId { get; private set; }
        public string Title { get; private set; }
        public GoalCategory Category { get; private set; }
        public Money TargetAmount { get; private set; }
        public Money CurrentAmount { get; private set; }
        public DateTime TargetDate { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private readonly List<IDomainEvent> _domainEvents = new();
        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        private readonly List<Milestone> _milestones = new();
        public IReadOnlyCollection<Milestone> Milestones => _milestones.AsReadOnly();

        public void ClearDomainEvents() => _domainEvents.Clear();

        protected FinancialGoal()
        {
            Title = null!;
            TargetAmount = null!;
            CurrentAmount = null!;
        }

        public FinancialGoal(Guid userId, string title, Money targetAmount, DateTime targetDate, GoalCategory category)
        {
            Id = Guid.NewGuid();
            UserId = userId;
            Title = title;
            TargetAmount = targetAmount;
            CurrentAmount = new Money(0, targetAmount.Currency);
            TargetDate = targetDate;
            Category = category;
            CreatedAt = DateTime.UtcNow;
        }

        public void AddMilestone(string title, decimal amount)
        {
            var milestoneAmount = new Money(amount, TargetAmount.Currency);

            if (milestoneAmount.Amount > TargetAmount.Amount)
                throw new DomainException("O marco não pode ser maior que a meta total.");

            _milestones.Add(new Milestone(title, milestoneAmount));
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new DomainException("O valor do aporte deve ser estritamente positivo."); 

            CurrentAmount = new Money(CurrentAmount.Amount + amount, CurrentAmount.Currency);

            CheckMilestones();
        }

        private void CheckMilestones()
        {
            foreach (var milestone in _milestones.Where(m => !m.IsAchieved))
            {
                if (CurrentAmount.Amount >= milestone.TargetAmount.Amount)
                {
                    milestone.MarkAsAchieved();

                    _domainEvents.Add(new MilestoneAchievedEvent(this.Id, milestone.Title));
                }
            }
        }

        public decimal CalculateRequiredMonthlySavings()
        {
            var monthsRemaining = ((TargetDate.Year - DateTime.UtcNow.Year) * 12) + TargetDate.Month - DateTime.UtcNow.Month;

            if (monthsRemaining <= 0) return 0;

            var remainingAmount = TargetAmount.Amount - CurrentAmount.Amount;
            if (remainingAmount <= 0) return 0;

            return Math.Round(remainingAmount / monthsRemaining, 2);
        }
    }
}