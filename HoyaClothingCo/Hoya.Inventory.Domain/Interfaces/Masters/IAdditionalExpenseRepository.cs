using Hoya.Inventory.Domain.Entities.Masters;

namespace Hoya.Inventory.Domain.Interfaces.Masters
{
    public interface IAdditionalExpenseRepository
    {
        Task AddAsync(AdditionalExpense expense);
        Task<List<AdditionalExpense>> GetAllAsync();
    }
    
}
