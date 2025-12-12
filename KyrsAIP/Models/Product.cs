using System;
using System.Collections.Generic;

namespace KyrsAIP.Models;

public partial class Product
{
    public int Id { get; set; }

    public int SupplierId { get; set; }

    public string Name { get; set; } = null!;

    public string? Unit { get; set; }

    public decimal Quantity { get; set; }

    public decimal PurchasePrice { get; set; }

    public decimal SalePrice { get; set; }

    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();

    public virtual Supplier Supplier { get; set; } = null!;
}
