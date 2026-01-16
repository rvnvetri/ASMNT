using Amazon;
using Amazon.SimpleNotificationService;
using Amazon.SimpleNotificationService.Model;
using Microsoft.Extensions.Configuration;

namespace ASMNT.Server.Services
{
    public interface ISmsSender
    {
        Task SendOtpAsync(string phoneNumber, string otp);
    }

    public class SnsSmsSender : ISmsSender
    {
        private readonly IConfiguration _config;

        public SnsSmsSender(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendOtpAsync(string phoneNumber, string otp)
        {
            var accessKey = _config["AWS:AccessKey"];
            var secretKey = _config["AWS:SecretKey"];
            var region = RegionEndpoint.GetBySystemName(_config["AWS:Region"]);

            using var client = new AmazonSimpleNotificationServiceClient(accessKey, secretKey, region);

            var request = new PublishRequest
            {
                Message = $"Your OTP code is {otp}",
                PhoneNumber = phoneNumber
            };

            await client.PublishAsync(request);
        }
    }
}
