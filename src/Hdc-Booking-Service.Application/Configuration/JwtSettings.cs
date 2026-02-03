namespace Hdc_Booking_Service.Application.Configuration
{
    public class JwtSettings
    {
        public string Issues { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public string Secret {  get; set; } = string.Empty;
        public int ExpityMinutes { get; set; }
    }
}
