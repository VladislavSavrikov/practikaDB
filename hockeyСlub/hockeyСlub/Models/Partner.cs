using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Partner
{
    public int PartnerId { get; set; }

    public string Name { get; set; } = null!;

    public string PartnerType { get; set; } = null!;

    public string? ContactName { get; set; }

    public string? ContactPhone { get; set; }

    public string? ContactEmail { get; set; }

    public string? Address { get; set; }

    public virtual ICollection<Sponsorcontract> Sponsorcontracts { get; set; } = new List<Sponsorcontract>();
}
