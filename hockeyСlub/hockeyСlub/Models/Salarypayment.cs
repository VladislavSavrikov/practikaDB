using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Salarypayment
{
    public int PaymentId { get; set; }

    public int ContractId { get; set; }

    public DateOnly PaymentDate { get; set; }

    public decimal Amount { get; set; }

    public string? Description { get; set; }

    public virtual Contract Contract { get; set; } = null!;
}
