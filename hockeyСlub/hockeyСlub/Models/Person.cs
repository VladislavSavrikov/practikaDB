using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Person
{
    public int PersonId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public DateOnly BirthDate { get; set; }

    public string Citizenship { get; set; } = null!;

    public string PersonType { get; set; } = null!;

    public virtual ICollection<Contract> Contracts { get; set; } = new List<Contract>();

    public virtual Player? Player { get; set; }

    public virtual Staff? Staff { get; set; }
}
