using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hoya.Inventory.Application.DTOs
{
    public class CustomerLoginRequest
    {
        public string EmailOrPhone { get; set; }
    }

    public class ValidateOtpRequest
    {
        public string EmailOrPhone { get; set; }
        public string Otp { get; set; }
    }
}
