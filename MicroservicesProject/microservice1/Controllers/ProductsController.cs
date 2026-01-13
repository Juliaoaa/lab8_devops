using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microservice1.Data;
using Microservice1.DTOs;
using Microservice1.Models;
using System.Text.Json;

namespace Microservice1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<ProductsController> _logger;

        public ProductsController(
            ApplicationDbContext context,
            IHttpClientFactory httpClientFactory,
            ILogger<ProductsController> logger)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct([FromBody] ProductDto productDto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Validation failed: {@Errors}", ModelState.Values.SelectMany(v => v.Errors));
                return BadRequest(new
                {
                    message = "Validation failed",
                    errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage))
                });
            }

            try
            {
                var product = new Product
                {
                    Name = productDto.Name,
                    Price = productDto.Price,
                    Quantity = productDto.Quantity,
                    Category = productDto.Category,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Product saved to database with ID: {Id}", product.Id);

                var processedData = await SendToMicroservice2(product);

                return Ok(new
                {
                    message = "Product created successfully",
                    productId = product.Id,
                    processedData = processedData
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating product");
                return StatusCode(500, new { message = "Internal server error", error = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            var products = await _context.Products.ToListAsync();
            return Ok(products);
        }

        [HttpGet("processed")]
        public async Task<IActionResult> GetProcessedProducts()
        {
            var processedProducts = await _context.ProcessedProducts.ToListAsync();
            return Ok(processedProducts);
        }

        private async Task<object> SendToMicroservice2(Product product)
        {
            try
            {
                var httpClient = _httpClientFactory.CreateClient();
                
                var dataToProcess = new
                {
                    name = product.Name,
                    price = product.Price,
                    quantity = product.Quantity,
                    category = product.Category
                };

                var response = await httpClient.PostAsJsonAsync(
                    "http://microservice2:5001/api/process",
                    dataToProcess);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<object>();
                    _logger.LogInformation("Data sent to microservice2 successfully");
                    return result;
                }
                else
                {
                    _logger.LogWarning("Failed to send data to microservice2: {StatusCode}", response.StatusCode);
                    return new { error = "Failed to process data in microservice2" };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending data to microservice2");
                return new { error = ex.Message };
            }
        }
    }
}