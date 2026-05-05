using MediatR;
using SovereignWealth.Application.DTOs;
using SovereignWealth.Application.Mappings;
using SovereignWealth.Domain.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace SovereignWealth.Application.Features.FinancialGoals.Commands
{
    public record AddMilestoneCommand(
        Guid GoalId,
        Guid UserId,
        string Title,
        decimal TargetAmount) : IRequest<GoalResponse>;

    public class AddMilestoneCommandHandler : IRequestHandler<AddMilestoneCommand, GoalResponse>
    {
        private readonly IFinancialGoalRepository _repository;

        public AddMilestoneCommandHandler(IFinancialGoalRepository repository)
        {
            _repository = repository;
        }

        public async Task<GoalResponse> Handle(AddMilestoneCommand request, CancellationToken cancellationToken)
        {
            var goal = await _repository.GetByIdAsync(request.GoalId);

            if (goal == null || goal.UserId != request.UserId)
                throw new UnauthorizedAccessException("Meta não encontrada ou acesso negado.");

            goal.AddMilestone(request.Title, request.TargetAmount);

            await _repository.UpdateAsync(goal);

            return goal.ToResponse(); 
        }
    }
}