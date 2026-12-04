using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hoya.Inventory.Domain.Entities;

namespace Hoya.Inventory.Application.Interfaces
{
    public interface IJwtService
    {
        Task<User> GetUser(string email);
        Task<Customer> GetCustomer(string emailOrPhone);

        Task AddUserAsync(string email,string password);
        string GenerateToken(string userId, string email, string role);
        Task<string> GenerateOtpAsync(string emailOrPhone);
        Task<bool> ValidateOtpAsync(string emailOrPhone, string otp);
    }
}
