using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Playerhistory
{
    public int HistoryId { get; set; }

    public int PlayerId { get; set; }

    public int PreviousClubId { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    public virtual Player Player { get; set; } = null!;

    public virtual Club PreviousClub { get; set; } = null!;
}
