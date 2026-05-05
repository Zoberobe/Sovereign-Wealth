using Microsoft.EntityFrameworkCore;
using SovereignWealth.Domain.Entities;
using SovereignWealth.Domain.Interfaces;
using SovereignWealth.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SovereignWealth.Infrastructure.Repositories
{
    public class FinancialGoalRepository : IFinancialGoalRepository
    {
        private readonly SovereignDbContext _context;

        public FinancialGoalRepository(SovereignDbContext context)
        {
            _context = context;
        }

        public async Task<FinancialGoal?> GetByIdAsync(Guid id)
        {
            return await _context.FinancialGoals.FindAsync(id);
        }

        public async Task<IEnumerable<FinancialGoal>> GetAllByUserIdAsync(Guid userId)
        {
            return await _context.FinancialGoals
                .Where(goal => goal.UserId == userId)
                .ToListAsync();
        }

        public async Task AddAsync(FinancialGoal goal)
        {
            await _context.FinancialGoals.AddAsync(goal);
            await _context.SaveChangesAsync(); 
        }

        public async Task UpdateAsync(FinancialGoal goal)
        {
            _context.FinancialGoals.Update(goal);
            await _context.SaveChangesAsync(); 
        }

        public async Task DeleteAsync(Guid id)
        {
            var goal = await _context.FinancialGoals.FindAsync(id);
            if (goal != null)
            {
                _context.FinancialGoals.Remove(goal);
                await _context.SaveChangesAsync(); 
            }
        }
    }
}