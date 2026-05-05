using MediatR;
using SovereignWealth.Application.DTOs;
using SovereignWealth.Application.Mappings; 
using SovereignWealth.Domain.Interfaces;


namespace SovereignWealth.Application.Features.FinancialGoals.Queries
{
    public record GetMyGoalsQuery(Guid UserId) : IRequest<IEnumerable<GoalResponse>>;

    public class GetMyGoalsQueryHandler : IRequestHandler<GetMyGoalsQuery, IEnumerable<GoalResponse>>
    {
        private readonly IFinancialGoalRepository _repository;

        public GetMyGoalsQueryHandler(IFinancialGoalRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<GoalResponse>> Handle(GetMyGoalsQuery request, CancellationToken cancellationToken)
        {
            var goals = await _repository.GetAllByUserIdAsync(request.UserId);

            return goals.Select(goal => goal.ToResponse());
        }
    }
}