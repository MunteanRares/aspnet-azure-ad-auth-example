using aspnet_azure_ad_auth_example.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace aspnet_azure_ad_auth_example.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserDataController : Controller
    {
        [Authorize]
        [HttpGet("GetData")]
        public IActionResult GetData()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return Ok(new SSDataDTO
                {
                    RealName = User.Claims.ElementAt(2).Value,
                    SecurityIdentifier = User.Claims.ElementAt(6).Value,
                    UniqueTokenIdentifier = User.Claims.ElementAt(9).Value
                });
            }

            return Ok(new SSDataDTO {});
        }
    }
}
