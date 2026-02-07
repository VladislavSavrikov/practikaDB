using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Transfersstatus
{
    public int StatusId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Transfer> Transfers { get; set; } = new List<Transfer>();
}
