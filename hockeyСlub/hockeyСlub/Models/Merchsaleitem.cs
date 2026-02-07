using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Merchsaleitem
{
    public int SaleId { get; set; }

    public int ProductId { get; set; }

    public int Quantity { get; set; }

    public decimal PriceAtSale { get; set; }

    public virtual Merchproduct Product { get; set; } = null!;

    public virtual Merchsale Sale { get; set; } = null!;
}
