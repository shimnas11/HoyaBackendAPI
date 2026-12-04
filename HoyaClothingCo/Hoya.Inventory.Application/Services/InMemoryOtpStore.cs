using System.Collections.Concurrent;
using Hoya.Inventory.Application.Interfaces;

namespace Hoya.Inventory.Application.Services
{
    public class InMemoryOtpStore : IOtpStore
    {
        private readonly ConcurrentDictionary<string, string> _store = new();

        public void StoreOtp(string key, string otp)
        {
            _store[key] = otp;
        }

        public bool TryGetOtp(string key, out string otp)
        {
            return _store.TryGetValue(key, out otp);
        }

        public void RemoveOtp(string key)
        {
            _store.TryRemove(key, out _);
        }
    }
}