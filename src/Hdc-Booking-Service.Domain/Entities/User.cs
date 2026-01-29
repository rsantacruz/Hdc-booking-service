using Hdc_Booking_Service.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hdc_Booking_Service.Domain.Entities
{
    public class User : BaseEntity
    {
        public string Email { get; private set; }
        public string PasswordHash { get; private set; }
        public bool IsActive {  get; private set; }

        public User() { }

        public User (string email, string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new DomainException("E-mail is required.");

            Email = email.ToLowerInvariant();
            PasswordHash = passwordHash;
            IsActive = true;
        }

        public void Deactivate()
        {
            IsActive = false;
            MarkUpdated();
        }
    }
}
