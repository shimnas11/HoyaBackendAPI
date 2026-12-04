using Hoya.Inventory.Application.DTOs;
using Hoya.Inventory.Domain.DTO;
using Hoya.Inventory.Domain.Entities.Masters;
using Hoya.Inventory.Domain.Enums;
using Hoya.Inventory.Domain.Interfaces.Masters;

namespace Hoya.Inventory.Infrastructure.Repository.Masters
{
    public class MasterRepository : IMasterRepository
    {
        public Task<MasterDto> GetAllAsync()
        {
            var setTypes = Enum.GetValues<SetType>()
        .Select(x => x.ToString())
        .ToList();

            var workTypes = Enum.GetValues<WorkType>()
                .Select(x => x.ToString())
                .ToList();

            var materialTypes = Enum.GetValues<Domain.Enums.MaterialType>()
                .Select(x => x.ToString())
                .ToList();

            var result = new MasterDto
            {
                MaterialTypes = materialTypes,
                SetTypes = setTypes,
                WorkTypes = workTypes
            };

            return Task.FromResult(result);
        }
    }
}
