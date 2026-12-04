using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hoya.Inventory.Domain.Entities
{
   
    public class User
    {
        public string Id { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
    }

    public class Customer
    {
        public string Id { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
    }
}
