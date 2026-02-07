using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Otherfinancialtransaction
{
    public int TransactionId { get; set; }

    public int ClubId { get; set; }

    public DateOnly TransactionDate { get; set; }

    public string TransactionType { get; set; } = null!;

    public decimal Amount { get; set; }

    public string? Description { get; set; }

    public virtual Club Club { get; set; } = null!;
}
