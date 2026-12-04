using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using Hoya.Inventory.Application.Interfaces;
using Hoya.Inventory.Domain.Entities;
using Hoya.Inventory.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace Hoya.Inventory.Application.Services
{
    // ... existing code ...

    public class JwtService : IJwtService
    {
        private readonly IConfiguration _config;
        private readonly IUserRepository _userRepository;
        private readonly IOtpStore _otpStore;
        private readonly HttpClient _httpClient;

        public JwtService(
            IConfiguration config,
            IUserRepository userRepository,
            IOtpStore otpStore,
            HttpClient httpClient // Inject HttpClient
        )
        {
            _config = config;
            _userRepository = userRepository;
            _otpStore = otpStore;
            _httpClient = httpClient;
        }

        public async Task<string> GenerateOtpAsync(string emailOrPhone)
        {
            var user = await _userRepository.GetCustomerAsync(emailOrPhone);
            if (user == null)
            {
                throw new Exception("User not found.");
            }

            var otp = new Random().Next(100000, 999999).ToString();
            _otpStore.StoreOtp(emailOrPhone, otp);

            // Send OTP via MSG91
            await SendOtpViaMsg91Async(user.Phone, otp);

            return otp;
        }

        private async Task SendOtpViaMsg91Async(string mobile, string otp)
        {
            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Post,
                RequestUri = new Uri($"https://control.msg91.com/api/v5/otp?template_id=YOUR_TEMPLATE_ID&mobile={mobile}"),
                Headers =
                {
                    { "authkey", "YOUR_MSG91_AUTHKEY" },
                },
                Content = new StringContent($"{{\"Param1\": \"{otp}\"}}")
                {
                    Headers =
                    {
                        ContentType = new MediaTypeHeaderValue("application/json")
                    }
                }
            };

            using var response = await _httpClient.SendAsync(request);
            response.EnsureSuccessStatusCode();
            var body = await response.Content.ReadAsStringAsync();
            Console.WriteLine(body);
        }

        // ... rest of your code ...
    }
}