namespace aspnet_azure_ad_auth_example.Models
{
    public class StatusCheckDTO
    {
        public bool IsLoggedIn { get; set; } = false;
        public string? Username { get; set; } = string.Empty;
    }
}
