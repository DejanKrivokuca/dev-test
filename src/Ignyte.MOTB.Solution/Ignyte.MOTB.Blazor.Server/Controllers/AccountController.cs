using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Ignyte.MOTB.Blazor.Server.Services;
using Azure.Core;
using Ignyte.MOTB.RazorComponents.SharedClasses;

namespace Ignyte.MOTB.Blazor.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccountController : ControllerBase
    {
        private readonly IEmailSender _emailSender;

        public AccountController(IEmailSender emailSender)
        {
            _emailSender = emailSender;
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
