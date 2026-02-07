using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Inventoryitem
{
    public int ItemId { get; set; }

    public int TeamId { get; set; }

    public string Name { get; set; } = null!;

    public string Category { get; set; } = null!;

    public int Quantity { get; set; }

    public string ItemCondition { get; set; } = null!;

    public DateOnly PurchaseDate { get; set; }

    public decimal Price { get; set; }

    public string? SupplierName { get; set; }

    public virtual Team Team { get; set; } = null!;
}
