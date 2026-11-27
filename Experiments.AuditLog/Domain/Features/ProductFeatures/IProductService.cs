using Experiments.AuditLog.Domain.Common;
using Experiments.AuditLog.Domain.Models;

namespace Experiments.AuditLog.Domain.Features.ProductFeatures;

public interface IProductService
{
    Task<Result<ProductListResponseModel>> GetProductsAsync(ProductListRequestModel request);
    Task<Result<ProductCreateResponseModel>> CreateProductAsync(ProductCreateRequestModel request);
    Task<Result<ProductUpdateResponseModel>> UpdateProductAsync(ProductUpdateRequestModel request);
    Task<Result<ProductDeleteResponseModel>> DeleteProductAsync(ProductDeleteRequestModel request);
}
