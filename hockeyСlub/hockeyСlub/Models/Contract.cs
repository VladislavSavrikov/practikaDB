using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Contract
{
    public int ContractId { get; set; }

    public int PersonId { get; set; }

    public DateOnly StartDate { get; set; }

    public DateOnly EndDate { get; set; }

    public decimal Salary { get; set; }

    public string ContractType { get; set; } = null!;

    public string? AgentName { get; set; }

    public string? Notes { get; set; }

    public virtual Person Person { get; set; } = null!;

    public virtual ICollection<Salarypayment> Salarypayments { get; set; } = new List<Salarypayment>();
}
