using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Transfer
{
    public int TransferId { get; set; }

    public int PlayerId { get; set; }

    public int FromClubId { get; set; }

    public int ToClubId { get; set; }

    public DateOnly TransferDate { get; set; }

    public decimal? TransferValue { get; set; }

    public int StatusId { get; set; }

    public virtual Club FromClub { get; set; } = null!;

    public virtual Player Player { get; set; } = null!;

    public virtual Transfersstatus Status { get; set; } = null!;

    public virtual Club ToClub { get; set; } = null!;

    public virtual ICollection<Transferpayment> Transferpayments { get; set; } = new List<Transferpayment>();
}
