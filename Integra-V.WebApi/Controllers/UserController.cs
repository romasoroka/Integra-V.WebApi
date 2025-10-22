using Integra_V.Application.Services.Abstractions;
using Integra_V.Application.Users.Commands;
using Integra_V.Domain.Constants;
using Integra_V.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Integra_V.WebApi.Controllers
{
    [Route("api/[controller]")]
    public class UserController : Controller
    {
        private readonly IUserService _service;

        public UserController(IUserService service)
        {
            _service = service;
        }

        [HttpPost]
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<IActionResult> Create([FromBody] CreateUserCommand user)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var created = await _service.CreateUserAsync(user);
            return Ok(created);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0");

            var result = await _service.DeleteAsync(id);
            return result ? NoContent() : NotFound();
        }
    }
}
