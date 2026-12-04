namespace ProgettoAPI.Models.Configurations
{
    public class DemoAuthUser
    {
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public List<string> Roles { get; set; } = new();
    }
}
