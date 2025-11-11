using System.Security.Claims;

namespace aspnet_azure_ad_auth_example.Models
{
    public class SSDataDTO
    {
        public string? RealName { get; set; } = string.Empty;
        public string? SecurityIdentifier {  get; set; } = string.Empty;
        public string? UniqueTokenIdentifier {  get; set; } = string.Empty;
    }
}
