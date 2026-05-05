using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SovereignWealth.Application.DTOs;
using SovereignWealth.Application.Features.FinancialGoals.Commands;
using SovereignWealth.Domain.Interfaces;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace SovereignWealth.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class FinancialGoalsController : ControllerBase
    {
        private readonly IFinancialGoalRepository _repository;
        private readonly IMediator _mediator; 

        public FinancialGoalsController(IFinancialGoalRepository repository, IMediator mediator)
        {
            _repository = repository;
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetMyGoals()
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out Guid userGuid))
                return Unauthorized();

            var goals = await _repository.GetAllByUserIdAsync(userGuid);

            var response = goals.Select(g => new
            {
                Id = g.Id,
                Title = g.Title,
                TargetAmount = g.TargetAmount.Amount,
                CurrentAmount = g.CurrentAmount.Amount,
                Currency = g.TargetAmount.Currency,
                TargetDate = g.TargetDate,
                RequiredMonthlySavings = g.CalculateRequiredMonthlySavings(),
                Milestones = g.Milestones.Select(m => new
                {
                    Title = m.Title,
                    TargetAmount = m.TargetAmount.Amount,
                    IsAchieved = m.IsAchieved
                })
            });

            return Ok(response);
        }
        [HttpPost]
        public async Task<IActionResult> CreateGoal([FromBody] CreateGoalCommand command)
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out Guid userGuid))
                return Unauthorized();

            var secureCommand = command with { UserId = userGuid };

            var response = await _mediator.Send(secureCommand);

            return Ok(response);
        }
        [HttpPost("{id}/deposit")]
        public async Task<IActionResult> DepositGoal(Guid id, [FromBody] DepositRequest request) 
        {
            var userIdString = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userIdString) || !Guid.TryParse(userIdString, out Guid userGuid))
                return Unauthorized();

            var command = new DepositCommand(id, request.Amount, userGuid);

            var response = await _mediator.Send(command);

            return Ok(response);
        }
    }
}