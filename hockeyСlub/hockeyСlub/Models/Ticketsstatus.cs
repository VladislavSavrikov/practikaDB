using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Ticketsstatus
{
    public int StatusId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
