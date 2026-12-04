using Hoya.Inventory.Domain.Entities.Masters;
using Hoya.Inventory.Domain.Entities.Misc;
using Hoya.Inventory.Domain.Interfaces.Masters;
using MediatR;

namespace Hoya.Inventory.Application.BusinessLogic.Masters
{
    public class CreateAdditionalExpenseCommandHandler : IRequestHandler<CreateAdditionalExpenseCommand, string>
    {
        private readonly IAdditionalExpenseRepository _repo;

        public CreateAdditionalExpenseCommandHandler(IAdditionalExpenseRepository repo)
        {
            _repo = repo;
        }
        public async Task<string> Handle(CreateAdditionalExpenseCommand request, CancellationToken cancellationToken)
        {
            var expense = new AdditionalExpense(request.expenseName,request.amount,request.remarks,"");

            await _repo.AddAsync(expense);
            return expense.Id;
        }
    }
}
