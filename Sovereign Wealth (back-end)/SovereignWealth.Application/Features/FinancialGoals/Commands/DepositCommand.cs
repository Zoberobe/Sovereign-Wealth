using MediatR;
using SovereignWealth.Application.DTOs;
using SovereignWealth.Application.Events;
using SovereignWealth.Application.Mappings;
using SovereignWealth.Domain.Interfaces;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace SovereignWealth.Application.Features.FinancialGoals.Commands
{
    public record DepositCommand(Guid GoalId, decimal Amount, Guid UserId) : IRequest<GoalResponse>;

    public class DepositCommandHandler : IRequestHandler<DepositCommand, GoalResponse>
    {
        private readonly IFinancialGoalRepository _repository;
        private readonly IMediator _mediator;

        public DepositCommandHandler(IFinancialGoalRepository repository, IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        public async Task<GoalResponse> Handle(DepositCommand request, CancellationToken cancellationToken)
        {
            var goal = await _repository.GetByIdAsync(request.GoalId);

            if (goal == null || goal.UserId != request.UserId)
                throw new UnauthorizedAccessException("Meta não encontrada ou acesso negado.");

            goal.Deposit(request.Amount);

            await _repository.UpdateAsync(goal);

            foreach (var domainEvent in goal.DomainEvents)
            {
                var type = typeof(DomainEventNotification<>).MakeGenericType(domainEvent.GetType());
                var notification = (INotification)Activator.CreateInstance(type, domainEvent)!;

                await _mediator.Publish(notification, cancellationToken);
            }

            goal.ClearDomainEvents();

            return goal.ToResponse();
        }
    }
}