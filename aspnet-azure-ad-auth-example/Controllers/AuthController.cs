using aspnet_azure_ad_auth_example.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace aspnet_azure_ad_auth_example.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : Controller
    {
        [HttpGet("login")]
        public IActionResult Login(string returnUrl = "http://localhost:3000")
        {
            return Challenge(new AuthenticationProperties { RedirectUri = returnUrl }, OpenIdConnectDefaults.AuthenticationScheme);
        }

        [HttpGet("logout")]
        public IActionResult Logout()
        {
            return SignOut(new AuthenticationProperties { RedirectUri = "http://localhost:3000" }, OpenIdConnectDefaults.AuthenticationScheme, "Cookies");
        }

        [HttpGet("status")]
        public IActionResult Status()
        {
            if (User.Identity != null && User.Identity.IsAuthenticated)
            {
                return Ok(new StatusCheckDTO
                {
                    IsLoggedIn = true,
                    Username = User.Identity.Name,
                });
            }

            return Ok(new StatusCheckDTO{IsLoggedIn = false});
        }
    }
}
