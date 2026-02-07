using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Ticketsalepayment
{
    public int PaymentId { get; set; }

    public int TicketId { get; set; }

    public DateOnly PaymentDate { get; set; }

    public decimal Amount { get; set; }

    public string? Description { get; set; }

    public virtual Ticket Ticket { get; set; } = null!;
}
