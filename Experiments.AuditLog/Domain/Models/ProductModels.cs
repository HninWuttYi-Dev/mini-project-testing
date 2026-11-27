 namespace Experiments.AuditLog.Domain.Models;

public class ProductItemDto
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ProductListRequestModel
{
}

public class ProductListResponseModel
{
    public List<ProductItemDto> Products { get; set; } = [];
}

public class ProductCreateRequestModel
{
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int UserId { get; set; }
}

public class ProductCreateResponseModel
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ProductUpdateRequestModel
{
    public int ProductId { get; set; }
    public string? Name { get; set; }
    public decimal? Price { get; set; }
    public int UserId { get; set; }
}

public class ProductUpdateResponseModel
{
    public int ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
}

public class ProductDeleteRequestModel
{
    public int ProductId { get; set; }
    public int UserId { get; set; }
}

public class ProductDeleteResponseModel
{
    public int ProductId { get; set; }
    public string Message { get; set; } = string.Empty;
}
