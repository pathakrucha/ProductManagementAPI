using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProductManagementAPI.Application.DTOs;
using ProductManagementAPI.Application.Interfaces;

namespace ProductManagementAPI.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;
        private readonly ILogger<ProductController> _logger;

        public ProductController(
            IProductService service,
            ILogger<ProductController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation("Fetching all products.");

            var products = await _service.GetAllAsync();

            _logger.LogInformation("Products fetched successfully.");

            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            _logger.LogInformation("Fetching product with Id {Id}", id);

            var product = await _service.GetByIdAsync(id);

            if (product == null)
            {
                _logger.LogWarning("Product with Id {Id} not found.", id);
                return NotFound();
            }

            _logger.LogInformation("Product found.");

            return Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> Create(ProductRequestDto productDto)
        {
            _logger.LogInformation("Creating new product.");

            await _service.AddAsync(productDto);

            _logger.LogInformation("Product created successfully.");

            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ProductRequestDto productDto)
        {
            _logger.LogInformation("Updating product with Id {Id}", id);

            await _service.UpdateAsync(id, productDto);

            _logger.LogInformation("Product updated successfully.");

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            _logger.LogInformation("Deleting product with Id {Id}", id);

            await _service.DeleteAsync(id);

            _logger.LogInformation("Product deleted successfully.");

            return NoContent();
        }
    }
}