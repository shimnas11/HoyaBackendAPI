using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hoya.Inventory.Domain.Entities.Masters;

namespace Hoya.Inventory.Domain.Interfaces.Masters
{
    public interface IMasterRepository
    {
        Task<MasterDto> GetAllAsync();
    }
}
