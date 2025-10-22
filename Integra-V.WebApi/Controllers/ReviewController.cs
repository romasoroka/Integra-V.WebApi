using Integra_V.Application.Reviews.Commands;
using Integra_V.Application.Services;
using Integra_V.Application.Services.Abstractions;
using Integra_V.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Integra_V.WebApi.Controllers
{
    [Route("api/[controller]")]
    public class ReviewController : Controller
    {
        private readonly IReviewService _reviewService;

        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService ?? throw new ArgumentNullException(nameof(reviewService));
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var reviews = await _reviewService.GetAllAsync();
            return Ok(reviews);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0");

            var review = await _reviewService.GetByIdAsync(id);
            if (review == null)
                return NotFound();

            return Ok(review);
        }

        [HttpPost]
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<IActionResult> Create([FromForm] CreateReviewCommand command)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var created = await _reviewService.CreateAsync(command);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }


        [HttpPut]
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<IActionResult> Update([FromForm] UpdateReviewCommand command)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var success = await _reviewService.UpdateAsync(command);
            return success ? NoContent() : NotFound();
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<IActionResult> Delete(int id)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0");

            var success = await _reviewService.DeleteAsync(id);
            return success ? NoContent() : NotFound();
        }
    }
}
