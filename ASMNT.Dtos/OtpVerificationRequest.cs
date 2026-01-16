using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ASMNT.Dtos
{
    public class OtpVerificationRequest
    {
        public string VerifyPhoneNumber { get; set; }
        public string Otp { get; set; }

        public int SpecialitiesId { get; set; }
        public int EpaInfoId { get; set; }


    }
}
