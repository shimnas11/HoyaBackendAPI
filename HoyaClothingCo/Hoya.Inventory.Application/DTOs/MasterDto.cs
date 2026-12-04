using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hoya.Inventory.Application.DTOs
{
    public class MasterDto
    {
        public List<string> MaterialTypes { get; set; } = new();
        public List<string> SetTypes { get; set; } = new();
        public List<string> WorkTypes { get; set; } = new();
    }
}
