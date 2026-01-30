using Hdc_Booking_Service.Application.Interfaces.Tenancy;

namespace Hdc_Booking_Service.API.Services
{
    public class TenantContext : ITenantContext
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TenantContext(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid TenantId
        {
            get
            {
                var tenantIdClaim = _httpContextAccessor.HttpContext?.User?.FindFirst("tenantId");
                if (tenantIdClaim == null)
                    throw new Exception("TenantId not found in JWT token.");

                return Guid.Parse(tenantIdClaim.Value);
            }
        }
    }
}
