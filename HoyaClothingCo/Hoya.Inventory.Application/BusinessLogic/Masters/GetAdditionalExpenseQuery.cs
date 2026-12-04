using Hoya.Inventory.Domain.Entities.Misc;
using MediatR;

namespace Hoya.Inventory.Application.BusinessLogic.Masters
{
    public class GetAdditionalExpenseQuery():IRequest<List<AdditionalExpense>>;
}
