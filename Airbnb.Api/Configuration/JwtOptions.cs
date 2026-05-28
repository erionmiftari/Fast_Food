namespace Airbnb.Api.Configuration
{
    public class JwtOptions
    {
        public const string SectionName = "Jwt";

        public string Issuer { get; set; } = "Airbnb.Api";
        public string Audience { get; set; } = "Airbnb.Frontend";
        public string SigningKey { get; set; } = "change-this-local-development-signing-key-123456789";
        public int ExpirationMinutes { get; set; } = 480;
    }
}
