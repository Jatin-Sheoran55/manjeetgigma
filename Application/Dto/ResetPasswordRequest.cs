using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Dto
{
  public record ResetPasswordDto(int CountryCode, Int64 PhoneNumber, string Code, string NewPassword);
}
