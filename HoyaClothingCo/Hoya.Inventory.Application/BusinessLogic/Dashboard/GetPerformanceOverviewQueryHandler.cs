using Hoya.Inventory.Domain.DTO;
using Hoya.Inventory.Domain.Interfaces;
using MediatR;

namespace Hoya.Inventory.Application.BusinessLogic.Dashboard
{
    public class GetPerformanceOverviewQueryHandler : IRequestHandler<GetPerformanceOverviewQuery, BusinessPerformanceDto>
    {
        private readonly IDashboardRepository _repo;

        public GetPerformanceOverviewQueryHandler(IDashboardRepository repo)
        {
            _repo = repo;
        }

        public Task<BusinessPerformanceDto> Handle(GetPerformanceOverviewQuery request, CancellationToken cancellationToken)
        {
            return _repo.GetPerformanceOverviewAsync(request.Period,request.Year );
        }
    }
}
