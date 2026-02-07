using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Coachspecialization
{
    public int SpecializationId { get; set; }

    public int StaffId { get; set; }

    public string Specialization { get; set; } = null!;

    public virtual Staff Staff { get; set; } = null!;
}
