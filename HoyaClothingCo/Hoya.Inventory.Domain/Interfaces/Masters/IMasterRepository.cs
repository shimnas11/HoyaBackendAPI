using Hoya.Inventory.Domain.DTO;

namespace Hoya.Inventory.Domain.Interfaces.Masters
{
    public interface IMasterRepository
    {
        Task<MasterDto> GetAllAsync();
    }

}
