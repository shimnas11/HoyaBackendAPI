
using Hoya.Inventory.Domain.DTO;
using Hoya.Inventory.Domain.Entities.Masters;
using Hoya.Inventory.Domain.Interfaces.Masters;
using MediatR;

namespace Hoya.Inventory.Application.BusinessLogic.Masters
{
    public record GetMasterQuery() : IRequest<MasterDto>;

    public class GetMasterQueryHandler : IRequestHandler<GetMasterQuery, MasterDto>
    {
        private readonly IMasterRepository _repo;

        public GetMasterQueryHandler(IMasterRepository repo)
        {
            _repo = repo;
        }

        public  Task<MasterDto> Handle(GetMasterQuery request, CancellationToken cancellationToken)
        {
            return  _repo.GetAllAsync();
        }
    }
}
