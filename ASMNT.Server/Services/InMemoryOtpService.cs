using Microsoft.Extensions.Caching.Memory;

namespace ASMNT.Server.Services
{
    public interface IInMemoryOtpService
    {
        Task<string> GenerateOtpAsync(string key);
        Task<bool> ValidateOtpAsync(string key, string otp);
    }
    public class InMemoryOtpService : IInMemoryOtpService
    {
        private readonly IMemoryCache _cache;

        public InMemoryOtpService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public Task<string> GenerateOtpAsync(string key)
        {
            var otp = new Random().Next(100000, 999999).ToString();
            _cache.Set(key, otp, TimeSpan.FromMinutes(5));
            return Task.FromResult(otp);
        }

        public Task<bool> ValidateOtpAsync(string key, string otp)
        {
            if (_cache.TryGetValue(key, out string storedOtp) && storedOtp == otp)
            {
                _cache.Remove(key);
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }
    }
}
