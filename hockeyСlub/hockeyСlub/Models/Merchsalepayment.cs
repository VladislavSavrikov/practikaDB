using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Merchsalepayment
{
    public int PaymentId { get; set; }

    public int SaleId { get; set; }

    public DateOnly PaymentDate { get; set; }

    public decimal Amount { get; set; }

    public string? Description { get; set; }

    public virtual Merchsale Sale { get; set; } = null!;
}
