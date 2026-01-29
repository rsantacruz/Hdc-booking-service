using Hdc_Booking_Service.Domain.Common;

namespace Hdc_Booking_Service.Domain.Entities
{
    public class Tenant : BaseEntity
    {
        public string Name { get; private set; }
        public string Type { get; private set; }
        public string TimeZone { get; private set; }

        private Tenant() { }

        public Tenant(string name, string type, string timeZone)
        {
            if(string.IsNullOrWhiteSpace(name)) 
                throw new DomainException("Tenant name is required.");

            Name = name;
            Type = type;
            TimeZone = timeZone;
        }
    }
}
