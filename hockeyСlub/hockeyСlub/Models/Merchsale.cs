using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Merchsale
{
    public int SaleId { get; set; }

    public DateOnly SaleDate { get; set; }

    public decimal TotalAmount { get; set; }

    public string? CustomerInfo { get; set; }

    public virtual ICollection<Merchsaleitem> Merchsaleitems { get; set; } = new List<Merchsaleitem>();

    public virtual ICollection<Merchsalepayment> Merchsalepayments { get; set; } = new List<Merchsalepayment>();
}
