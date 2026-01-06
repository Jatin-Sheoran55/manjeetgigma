using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dto
{
   
        public record VerifyOtpRequest(int CountryCode, Int64 PhoneNumber, string Code);
    
}
