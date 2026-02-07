using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Sponsorobligation
{
    public int ObligationId { get; set; }

    public int SponsorContractId { get; set; }

    public string Description { get; set; } = null!;

    public DateOnly? DueDate { get; set; }

    public int StatusId { get; set; }

    public DateOnly? FulfillmentDate { get; set; }

    public string? Proof { get; set; }

    public virtual Sponsorcontract SponsorContract { get; set; } = null!;

    public virtual Sponsorobligationsstatus Status { get; set; } = null!;
}
