using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hoya.Inventory.Domain.DTO;

namespace Hoya.Inventory.Domain.Interfaces
{
    public interface IDashboardRepository
    {
        Task<DashboardDTO> GetDashboardOverviewAsync();
        Task<List<HotSellingProductDTO>> GetHotSellingProductsAsync();
        Task<List<ExhibitionOverviewDTO>> GetExhibitionOverviewAsync();
        Task<BusinessPerformanceDto> GetPerformanceOverviewAsync(string period, int? year);
    }
}
