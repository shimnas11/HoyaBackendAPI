using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hoya.Inventory.Domain.Entities.Misc
{
    public class AdditionalExpense : AggregateRoot
    {
        public string ExpenseName { get; private set; }

        public decimal Amount { get; private set; }

        public string? Remark { get; private set; }

        public AdditionalExpense(string expenseName, decimal amount, string remarks, string userId)
        {
            ExpenseName = expenseName;
            Amount = amount;
            Remark = remarks;

        }


    }
}
