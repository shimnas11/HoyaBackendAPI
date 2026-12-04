using Hoya.Inventory.Domain.DTO;
using Hoya.Inventory.Domain.Entities.Masters;
using Hoya.Inventory.Domain.Interfaces;
using MediatR;

namespace Hoya.Inventory.Application.BusinessLogic.Masters
{
    public record GetAdditionalExpenseQuery() : IRequest<List<AdditionalExpense>>;
}
