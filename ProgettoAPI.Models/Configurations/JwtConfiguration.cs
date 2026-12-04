namespace ProgettoAPI.Models.Configurations
{
    public class JwtConfiguration
    {
        public string Key { get; set; } = string.Empty;
        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;
        public int ExpireMinutes { get; set; } = 60;
        public int ExpireDays { get; set; } = 1;
    }
}
