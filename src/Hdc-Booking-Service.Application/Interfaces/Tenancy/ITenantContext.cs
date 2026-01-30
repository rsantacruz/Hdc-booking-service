namespace Hdc_Booking_Service.Application.Interfaces.Tenancy
{
    public interface ITenantContext
    {
        Guid TenantId { get; }
    }
}
