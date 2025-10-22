using Integra_V.Application.Emails.Commands;
using Integra_V.Application.Services.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace Integra_V.WebApi.Controllers
{
    [Route("api/[controller]")]
    public class EmailController : Controller
    {
        private readonly IEmailService _emailService;

        public EmailController(IEmailService emailService)
        {
            _emailService = emailService;
        }

        [HttpPost("send")]
        public async Task<IActionResult> Send([FromBody] SendRequestCommand request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _emailService.SendEmailAsync(request);
            return Ok(new { message = "Email sent successfully" });
        }
    }
}
