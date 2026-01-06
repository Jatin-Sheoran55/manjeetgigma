using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string UserName { get; set; } = string.Empty;

        public int CountryCode { get; set; }
        public long PhoneNumber { get; set; }

        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public bool IsPhoneVerified { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }

}
