using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace Experiments.Logging.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(ILogger<ProductsController> logger)
    {
        _logger = logger;
    }

    [HttpGet]
    public IActionResult GetProducts()
    {
        _logger.LogInformation("GetProducts => Called");

        var products = new List<string> { "Product1", "Product2", "Product3" };

        Log.Information("GetProducts => Retrieved {ProductCount} products", products.Count);

        return Ok(products);
    }

    [HttpPost]
    public IActionResult CreateProduct([FromBody] CreateProductRequest request)
    {
        _logger.LogInformation("CreateProduct => Creating product: {ProductName}", request.ProductName);

        if (string.IsNullOrEmpty(request.ProductName))
        {
            Log.Warning("CreateProduct => Empty product name provided");
            return BadRequest("Product name cannot be empty");
        }

        _logger.LogInformation("CreateProduct => Product created successfully: {ProductName}", request.ProductName);

        return Ok($"Product {request.ProductName} created");
    }

    public record CreateProductRequest(string ProductName);

    [HttpGet("{id}")]
    public IActionResult GetProduct(int id)
    {
        try
        {
            Log.Information("GetProduct => Getting product with ID: {ProductId}", id);

            if (id <= 0)
            {
                _logger.LogWarning("GetProduct => Invalid product ID: {ProductId}", id);
                return BadRequest("Invalid product ID");
            }

            var product = $"Product{id}";
            _logger.LogInformation("GetProduct => Product found: {ProductName}", product);

            return Ok(product);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "GetProduct => Error getting product with ID: {ProductId}", id);
            return StatusCode(500, "Internal server error");
        }
    }
}
