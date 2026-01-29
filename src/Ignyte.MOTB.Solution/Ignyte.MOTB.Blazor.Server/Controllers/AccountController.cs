using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Ignyte.MOTB.Blazor.Server.Services;
using Azure.Core;
using Ignyte.MOTB.RazorComponents.SharedClasses;
using Ignyte.MOTB.DataAccess.Users;

namespace Ignyte.MOTB.Blazor.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IEmailSender _emailSender;
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountController(IEmailSender emailSender, UserManager<ApplicationUser> userManager)
        {
            _emailSender = emailSender;
            _userManager = userManager;
        }

        /// <summary>
        /// Check if a user exists by email address
        /// </summary>
        [HttpGet("exists")]
        public async Task<ActionResult<bool>> CheckUserExists([FromQuery] string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return BadRequest(new { Error = "Email is required" });
            }

            var user = await _userManager.FindByEmailAsync(email);
            return Ok(new { Exists = user != null });
        }

        [HttpPost("invite")]
        public async Task<ActionResult> InviteEmail([FromBody] EmailRequest request)
        {

            try
            {
                await _emailSender.SendJoinGroupEmailWithTemplateAsync(request.Email, request.Subject, request.EmailData);
                return Ok(new { Message = "Invite sent successfully." });
            }
            catch (Exception ex)
            {
                // Log the exception
                return StatusCode(500, new { Error = ex.Message });
            }
        }
    }
}
