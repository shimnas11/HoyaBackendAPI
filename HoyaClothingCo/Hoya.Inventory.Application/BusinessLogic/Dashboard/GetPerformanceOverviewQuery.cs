using Hoya.Inventory.Domain.DTO;
using MediatR;

namespace Hoya.Inventory.Application.BusinessLogic.Dashboard
{
    public record GetPerformanceOverviewQuery(string Period, int? Year) : IRequest<BusinessPerformanceDto>;
}
