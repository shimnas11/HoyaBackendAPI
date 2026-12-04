using MediatR;

namespace Hoya.Inventory.Application.BusinessLogic.Masters
{
    public record CreateAdditionalExpenseCommand(string expenseName, decimal amount, string remarks
    ) : IRequest<string>;

}
