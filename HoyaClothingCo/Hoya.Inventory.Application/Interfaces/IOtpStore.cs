namespace Hoya.Inventory.Application.Interfaces
{
    public interface IOtpStore
    {
        void StoreOtp(string key, string otp);
        bool TryGetOtp(string key, out string otp);
        void RemoveOtp(string key);
    }
}
