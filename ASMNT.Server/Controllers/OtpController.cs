using ASMNT.Dtos;
using ASMNT.Server.Models;
using ASMNT.Server.Services;
using ASMNT.Server.Services.Staff;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Twilio;
using Twilio.Rest.Verify.V2.Service;

namespace ASMNT.Server.Controllers
{
    [ApiController]
    [Route("api/otp")]
    public class OtpController : BaseController
    {
        private readonly TwilioOptions _twilioOptions;

        private readonly IStaffService _staffService;
        private readonly UserManager<ApplicationUser> _userManager;

        public OtpController(IOptions<TwilioOptions> options,IStaffService staffService, UserManager<ApplicationUser> userManager)
        {
            _twilioOptions = options.Value;
            TwilioClient.Init(_twilioOptions.AccountSid, _twilioOptions.AuthToken);
            _staffService = staffService;
            _userManager = userManager;
        }

        [HttpPost("send-otp")]
        public async Task<IActionResult> SendOtp([FromBody] OtpDto request)
        {
            var verification = await VerificationResource.CreateAsync(
                to: $"+1{request.phoneNumber}",
                channel: "sms",
                pathServiceSid: _twilioOptions.VerifyServiceSid);

            return Ok(new { status = verification.Status });
        }

        [HttpPost("verify-otp")]
        public async Task<IActionResult> VerifyOtp([FromBody] OtpVerificationRequest request)
        {
            var verificationCheck = await VerificationCheckResource.CreateAsync(
                to: $"+1{request.VerifyPhoneNumber}",
                code: request.Otp,
                pathServiceSid: _twilioOptions.VerifyServiceSid);

            OtpTransInfoDto otpTransInfoDto = new OtpTransInfoDto();
            otpTransInfoDto.EpaInfoId = request.EpaInfoId;
            otpTransInfoDto.PhoneNumber = request.VerifyPhoneNumber;
            otpTransInfoDto.SpecialitiesId = request.SpecialitiesId;
            //await _staffService.CreateOtpData(otpTransInfoDto);


            if (verificationCheck.Status == "approved")
            {
                await _staffService.CreateOtpData(otpTransInfoDto);
                return Ok(new { verified = true });
            }            

             return BadRequest(new { verified = false });
        }

        [HttpGet("get-performance-level/{eid:int}")]
        public async Task<IActionResult> GetPerformacnceList([FromRoute] int eid)
        {
            return Ok(await _staffService.PerformanceLevelListByEpaId(eid));
        }

        [HttpPost("eperformance")]        
        public async Task<IActionResult> SavePerformanceLevel([FromBody ] AssessmentEntryInfoDto request)
        {
            var user = await _userManager.FindByNameAsync(User.Identity.Name);
            request.StudentId = user.Id;
            return Ok(await _staffService.CreatePerformanceEntry(request));
        }

    }
}

