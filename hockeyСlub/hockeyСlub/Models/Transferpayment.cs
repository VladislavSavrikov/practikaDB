using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Transferpayment
{
    public int PaymentId { get; set; }

    public int TransferId { get; set; }

    public DateOnly PaymentDate { get; set; }

    public decimal Amount { get; set; }

    public string? Description { get; set; }

    public virtual Transfer Transfer { get; set; } = null!;
}
