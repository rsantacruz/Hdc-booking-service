using Hdc_Booking_Service.Domain.Common;
using Hdc_Booking_Service.Domain.Enums;

namespace Hdc_Booking_Service.Domain.Entities
{
    public class TenantUser : BaseEntity, ITenantEntity
    {
        public Guid TenantId { get; private set; }
        public Guid UserId { get; private set; }
        public UserRole Role { get; private set; }

        private TenantUser() { }

        public TenantUser(Guid tenantId, Guid userId, UserRole role)
        {
            TenantId = tenantId;
            UserId = userId;
            Role = role;
        }

        public void ChangeRole(UserRole newRole)
        {
            Role = newRole;
            MarkUpdated();
        }
    }
}
