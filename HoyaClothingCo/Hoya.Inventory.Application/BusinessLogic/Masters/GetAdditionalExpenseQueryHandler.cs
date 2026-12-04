using Hoya.Inventory.Domain.Entities.Masters;
using Hoya.Inventory.Domain.Entities.Misc;
using Hoya.Inventory.Domain.Interfaces.Masters;
using MediatR;

namespace Hoya.Inventory.Application.BusinessLogic.Masters
{
    public class GetAdditionalExpenseQueryHandler : IRequestHandler<GetAdditionalExpenseQuery, List<AdditionalExpense>>
    {
        private readonly IAdditionalExpenseRepository _repo;

        public GetAdditionalExpenseQueryHandler(IAdditionalExpenseRepository repo)
        {
            _repo = repo;
        }

        public Task<List<AdditionalExpense>> Handle(GetAdditionalExpenseQuery request, CancellationToken cancellationToken)
        {
            return _repo.GetAllAsync();
        }
    }
}
