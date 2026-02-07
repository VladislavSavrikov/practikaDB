using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Ticket
{
    public int TicketId { get; set; }

    public int MatchId { get; set; }

    public string Sector { get; set; } = null!;

    public int Row { get; set; }

    public int Seat { get; set; }

    public decimal Price { get; set; }

    public int StatusId { get; set; }

    public virtual Match Match { get; set; } = null!;

    public virtual Ticketsstatus Status { get; set; } = null!;

    public virtual ICollection<Ticketsalepayment> Ticketsalepayments { get; set; } = new List<Ticketsalepayment>();
}
