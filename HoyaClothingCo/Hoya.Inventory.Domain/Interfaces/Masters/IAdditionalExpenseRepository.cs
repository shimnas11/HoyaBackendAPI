using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hoya.Inventory.Domain.Entities.Misc;

namespace Hoya.Inventory.Domain.Interfaces.Masters
{
    public interface IAdditionalExpenseRepository
    {
        Task  AddAsync(AdditionalExpense expense);
        Task<List<AdditionalExpense>> GetAllAsync();
    }
}
