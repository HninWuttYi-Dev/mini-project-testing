using Experiments.ClosedXML.Models;
using Experiments.ClosedXML.Services;
using Microsoft.AspNetCore.Mvc;

namespace Experiments.ClosedXML.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExportController : ControllerBase
{
    private readonly ExcelExportService _excelExportService;

    public ExportController(ExcelExportService excelExportService)
    {
        _excelExportService = excelExportService;
    }

    [HttpGet("products")]
    public async Task<IActionResult> ExportProducts()
    {
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "Gaming Laptop", Price = 2500.00m, StockQuantity = 30 },
            new Product { Id = 2, Name = "RGB Mouse", Price = 75.50m, StockQuantity = 150 },
            new Product { Id = 3, Name = "Curved Monitor", Price = 650.00m, StockQuantity = 80 }
        };

        var excelData = await _excelExportService.ExportProductsToExcelAsync(products);
        var fileName = $"Products_ClosedXML_{DateTime.UtcNow:yyyyMMdd_HHmmss}.xlsx";
        var mimeType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

        return File(excelData, mimeType, fileName);
    }
}
