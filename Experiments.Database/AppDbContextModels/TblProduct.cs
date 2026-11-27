using System;
using System.Collections.Generic;

namespace Experiments.Database.AppDbContextModels;

public partial class TblProduct
{
    public int ProductId { get; set; }

    public string Name { get; set; } = null!;

    public decimal Price { get; set; }

    public DateTime CreatedAt { get; set; }
}
