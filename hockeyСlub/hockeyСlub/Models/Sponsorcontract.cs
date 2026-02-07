using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Sponsorcontract
{
    public int SponsorContractId { get; set; }

    public int PartnerId { get; set; }

    public int ClubId { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public decimal Amount { get; set; }

    public string? Terms { get; set; }

    public virtual Club Club { get; set; } = null!;

    public virtual Partner Partner { get; set; } = null!;

    public virtual ICollection<Sponsorobligation> Sponsorobligations { get; set; } = new List<Sponsorobligation>();

    public virtual ICollection<Sponsorpayment> Sponsorpayments { get; set; } = new List<Sponsorpayment>();
}
