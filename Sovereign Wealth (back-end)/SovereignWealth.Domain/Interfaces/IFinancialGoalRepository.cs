using SovereignWealth.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SovereignWealth.Domain.Interfaces
{
    public interface IFinancialGoalRepository
    {
        Task<FinancialGoal?> GetByIdAsync(Guid id);
        Task<IEnumerable<FinancialGoal>> GetAllByUserIdAsync(Guid userId);
        Task AddAsync(FinancialGoal goal);
        Task UpdateAsync(FinancialGoal goal);
        Task DeleteAsync(Guid id);
    }
}