using Experiments.AuditLog.Domain.Common;
using Experiments.AuditLog.Domain.Features.ProductFeatures;
using Experiments.AuditLog.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace Experiments.AuditLog.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts()
    {
        var result = await _productService.GetProductsAsync(new ProductListRequestModel());
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.ErrorMessage);
    }

    [HttpPost]
    public async Task<IActionResult> CreateProduct([FromBody] ProductCreateRequestModel request)
    {
        var result = await _productService.CreateProductAsync(request);
        return result.IsSuccess ? Ok(result.Data) : BadRequest(result.ErrorMessage);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateProduct(int id, [FromBody] ProductUpdateRequestModel request)
    {
        request.ProductId = id;
        var result = await _productService.UpdateProductAsync(request);
        if (result.IsSuccess) return Ok(result.Data);

        return result.ErrorType == ErrorType.NotFound
            ? NotFound(result.ErrorMessage)
            : BadRequest(result.ErrorMessage);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteProduct(int id, [FromQuery] int userId)
    {
        var result = await _productService.DeleteProductAsync(new ProductDeleteRequestModel
        {
            ProductId = id,
            UserId = userId
        });
        if (result.IsSuccess) return Ok(result.Data);

        return result.ErrorType == ErrorType.NotFound
            ? NotFound(result.ErrorMessage)
            : BadRequest(result.ErrorMessage);
    }
}
