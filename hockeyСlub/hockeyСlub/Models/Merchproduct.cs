using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Merchproduct
{
    public int ProductId { get; set; }

    public int ClubId { get; set; }

    public string Name { get; set; } = null!;

    public string Category { get; set; } = null!;

    public string? Size { get; set; }

    public int StockQuantity { get; set; }

    public decimal Price { get; set; }

    public string? Description { get; set; }

    public virtual Club Club { get; set; } = null!;

    public virtual ICollection<Merchsaleitem> Merchsaleitems { get; set; } = new List<Merchsaleitem>();
}
