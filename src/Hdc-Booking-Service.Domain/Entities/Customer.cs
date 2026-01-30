using Hdc_Booking_Service.Domain.Common;
using Hdc_Booking_Service.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hdc_Booking_Service.Domain.Entities
{
    public class Customer : BaseEntity, ITenantEntity
    {
        public Guid TenantId { get; private set; }
        public Guid? UserId { get; private set; }

        public string Name { get; private set; }
        public string EmailEncrypted { get; private set; }
        public string PhoneEncrypted { get; private set; }

        public NotificationChannel PreferredNotificationChannel { get; private set; }

        private Customer() { }

        public Customer(Guid tenantId, string name, string emailEncrypted, string phoneEncrypted, NotificationChannel preferredNotificationChannel, Guid? userId = null)
        {
            if (string.IsNullOrWhiteSpace(emailEncrypted))
                throw new DomainException("Customer e-mail is required.");

            TenantId = tenantId;
            Name = name;
            EmailEncrypted = emailEncrypted;
            PhoneEncrypted = phoneEncrypted;
            PreferredNotificationChannel = preferredNotificationChannel;
            UserId = userId;
        }

        public void UpdatePreferredNotificationChannel(NotificationChannel newChannel)
        {
            PreferredNotificationChannel = newChannel;
            MarkUpdated();
        }
    }
}
