using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Sponsorpayment
{
    public int PaymentId { get; set; }

    public int SponsorContractId { get; set; }

    public DateOnly PaymentDate { get; set; }

    public decimal Amount { get; set; }

    public string? Description { get; set; }

    public virtual Sponsorcontract SponsorContract { get; set; } = null!;
}
