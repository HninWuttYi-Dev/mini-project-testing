using Experiments.AuditLog.Domain.Common;
using Experiments.AuditLog.Domain.Features.AuditLogFeatures;
using Experiments.AuditLog.Domain.Models;
using Experiments.Database.AppDbContextModels;
using Microsoft.EntityFrameworkCore;

namespace Experiments.AuditLog.Domain.Features.ProductFeatures;

public class ProductService : IProductService
{
    private readonly AppDbContext _db;
    private readonly IAuditLogService _auditLog;

    public ProductService(AppDbContext db, IAuditLogService auditLog)
    {
        _db = db;
        _auditLog = auditLog;
    }

    public async Task<Result<ProductListResponseModel>> GetProductsAsync(ProductListRequestModel request)
    {
        var products = await _db.TblProducts
            .AsNoTracking()
            .OrderByDescending(p => p.ProductId)
            .Select(p => new ProductItemDto
            {
                ProductId = p.ProductId,
                Name = p.Name,
                Price = p.Price,
                CreatedAt = p.CreatedAt
            })
            .ToListAsync();

        return Result<ProductListResponseModel>.Success(new ProductListResponseModel { Products = products });
    }

    public async Task<Result<ProductCreateResponseModel>> CreateProductAsync(ProductCreateRequestModel request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
            return Result<ProductCreateResponseModel>.Failure("Product name is required.", ErrorType.Validation);

        if (request.Price <= 0)
            return Result<ProductCreateResponseModel>.Failure("Price must be greater than 0.", ErrorType.Validation);

        var user = await _db.TblUsers.AsNoTracking().FirstOrDefaultAsync(u => u.UserId == request.UserId);
        if (user is null)
            return Result<ProductCreateResponseModel>.Failure($"User {request.UserId} not found.", ErrorType.NotFound);

        var product = new TblProduct
        {
            Name = request.Name.Trim(),
            Price = request.Price
        };

        await _db.TblProducts.AddAsync(product);
        await _db.SaveChangesAsync();

        await _auditLog.LogAsync(
            action: "Create",
            entityName: nameof(TblProduct),
            entityId: product.ProductId.ToString(),
            newValues: new { product.ProductId, product.Name, product.Price },
            userId: user.UserId,
            userName: user.UserName);

        return Result<ProductCreateResponseModel>.Success(new ProductCreateResponseModel
        {
            ProductId = product.ProductId,
            Name = product.Name,
            Price = product.Price,
            CreatedAt = product.CreatedAt
        });
    }

    public async Task<Result<ProductUpdateResponseModel>> UpdateProductAsync(ProductUpdateRequestModel request)
    {
        if (request.Price is <= 0)
            return Result<ProductUpdateResponseModel>.Failure("Price must be greater than 0.", ErrorType.Validation);

        var user = await _db.TblUsers.AsNoTracking().FirstOrDefaultAsync(u => u.UserId == request.UserId);
        if (user is null)
            return Result<ProductUpdateResponseModel>.Failure($"User {request.UserId} not found.", ErrorType.NotFound);

        var product = await _db.TblProducts.FirstOrDefaultAsync(p => p.ProductId == request.ProductId);
        if (product is null)
            return Result<ProductUpdateResponseModel>.Failure($"Product {request.ProductId} not found.", ErrorType.NotFound);

        var oldValues = new { product.ProductId, product.Name, product.Price };

        if (!string.IsNullOrWhiteSpace(request.Name)) product.Name = request.Name.Trim();
        if (request.Price.HasValue) product.Price = request.Price.Value;

        await _db.SaveChangesAsync();

        var newValues = new { product.ProductId, product.Name, product.Price };

        await _auditLog.LogAsync(
            action: "Update",
            entityName: nameof(TblProduct),
            entityId: product.ProductId.ToString(),
            oldValues: oldValues,
            newValues: newValues,
            userId: user.UserId,
            userName: user.UserName);

        return Result<ProductUpdateResponseModel>.Success(new ProductUpdateResponseModel
        {
            ProductId = product.ProductId,
            Name = product.Name,
            Price = product.Price
        });
    }

    public async Task<Result<ProductDeleteResponseModel>> DeleteProductAsync(ProductDeleteRequestModel request)
    {
        var user = await _db.TblUsers.AsNoTracking().FirstOrDefaultAsync(u => u.UserId == request.UserId);
        if (user is null)
            return Result<ProductDeleteResponseModel>.Failure($"User {request.UserId} not found.", ErrorType.NotFound);

        var product = await _db.TblProducts.FirstOrDefaultAsync(p => p.ProductId == request.ProductId);
        if (product is null)
            return Result<ProductDeleteResponseModel>.Failure($"Product {request.ProductId} not found.", ErrorType.NotFound);

        var oldValues = new { product.ProductId, product.Name, product.Price };

        _db.TblProducts.Remove(product);
        await _db.SaveChangesAsync();

        await _auditLog.LogAsync(
            action: "Delete",
            entityName: nameof(TblProduct),
            entityId: request.ProductId.ToString(),
            oldValues: oldValues,
            userId: user.UserId,
            userName: user.UserName);

        return Result<ProductDeleteResponseModel>.Success(new ProductDeleteResponseModel
        {
            ProductId = request.ProductId,
            Message = $"Product {request.ProductId} deleted."
        });
    }
}
