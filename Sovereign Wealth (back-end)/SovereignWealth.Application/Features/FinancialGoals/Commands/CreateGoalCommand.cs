using MediatR;
using SovereignWealth.Application.DTOs;
using SovereignWealth.Application.Mappings;
using SovereignWealth.Domain.Entities;
using SovereignWealth.Domain.Enums;
using SovereignWealth.Domain.Interfaces;
using SovereignWealth.Domain.ValueObjects;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace SovereignWealth.Application.Features.FinancialGoals.Commands
{
    public record CreateGoalCommand(
        string Title,
        decimal TargetAmount,
        string Currency,
        DateTime TargetDate,
        Guid UserId,
        GoalCategory Category) : IRequest<GoalResponse>;

    public class CreateGoalCommandHandler : IRequestHandler<CreateGoalCommand, GoalResponse>
    {
        private readonly IFinancialGoalRepository _repository;

        public CreateGoalCommandHandler(IFinancialGoalRepository repository)
        {
            _repository = repository;
        }

        public async Task<GoalResponse> Handle(CreateGoalCommand request, CancellationToken cancellationToken)
        {
            var targetMoney = new Money(request.TargetAmount, request.Currency);

            var goal = new FinancialGoal(
                request.UserId,
                request.Title,
                targetMoney,
                request.TargetDate,
                request.Category);

            await _repository.AddAsync(goal);

            return goal.ToResponse();
        }
    }
}