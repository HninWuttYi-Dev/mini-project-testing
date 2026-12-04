using ClosedXML.Excel;
using Experiments.ClosedXML.Models;

namespace Experiments.ClosedXML.Services;

/// <summary>
/// A service responsible for generating Excel files using ClosedXML.
/// </summary>
public class ExcelExportService
{
    /// <summary>
    /// Creates an Excel file from a list of products and returns it as a byte array.
    /// </summary>
    /// <param name="products">The list of products to export.</param>
    /// <returns>A byte array representing the Excel file.</returns>
    public async Task<byte[]> ExportProductsToExcelAsync(IEnumerable<Product> products)
    {
        using (var workbook = new XLWorkbook())
        {
            var worksheet = workbook.Worksheets.Add("Products");

            worksheet.Cell("A1").InsertTable(products);
            worksheet.Columns().AdjustToContents();

            using (var stream = new MemoryStream())
            {
                workbook.SaveAs(stream);
                return await Task.FromResult(stream.ToArray());
            }
        }
    }
}
