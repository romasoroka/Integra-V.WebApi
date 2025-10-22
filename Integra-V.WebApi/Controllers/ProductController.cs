using Integra_V.Application.Products.Commands;
using Integra_V.Application.Services;
using Integra_V.Application.Services.Abstractions;
using Integra_V.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Integra_V.WebApi.Controllers
{
    [Route("api/[controller]")]
    public class ProductController : Controller
    {
        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _service.GetAllAsync();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return BadRequest("Id must be greater than 0");

            var product = await _service.GetByIdAsync(id);
            return product != null ? Ok(product) : NotFound();
        }

        [HttpGet("category/{categoryId}")]
        public async Task<IActionResult> GetByCategory(int categoryId)
        {
            var products = await _service.GetByCategoryAsync(categoryId);
            return Ok(products);
        }

        [HttpGet("subcategory/{categoryId}")]
        public async Task<IActionResult> GetBySubCategory(int subcategoryId)
        {
            var products = await _service.GetBySubCategoryAsync(subcategoryId);
            return Ok(products);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchByName([FromQuery] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("Name parameter is required");

            var products = await _service.SearchByNameAsync(name);

            if (products == null || !products.Any())
                return NotFound("No products found with the given name");

            return Ok(products);
        }


        [HttpPost]
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<IActionResult> Create([FromBody] CreateProductCommand command)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var product = await _service.CreateAsync(command);
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }

        [Authorize(Roles = UserRoles.Admin)]
        [HttpPost("{productId:int}/images")]
        public async Task<IActionResult> UploadImages(int productId, [FromForm] List<IFormFile> images)
        {
            if (images == null || images.Count == 0)
                return BadRequest("No images uploaded.");

            if (productId <= 0)
                return BadRequest("Id must be greater than 0");

            await _service.AddImagesAsync(productId, images);
            return Ok(new { Message = "Images uploaded successfully." });
        }

        [Authorize(Roles = UserRoles.Admin)]
        [HttpDelete("{productId:int}/images")]
        public async Task<IActionResult> DeleteImage(int productId, [FromQuery] string imageUrl)
        {
            if (productId <= 0)
                return BadRequest("Id must be greater than 0");

            if (string.IsNullOrWhiteSpace(imageUrl))
                return BadRequest("Image URL must be provided.");

            var result = await _service.DeleteImageAsync(productId, imageUrl);
            if (!result)
                return NotFound("Product or image not found.");

            return Ok(new { Message = "Image deleted successfully." });
        }


        [HttpPut]
        [Authorize(Roles = UserRoles.Admin)]
        public async Task<IActionResult> Update([FromForm] UpdateProductCommand command)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = await _service.UpdateAsync(command);

            return result ? NoContent() : NotFound();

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
