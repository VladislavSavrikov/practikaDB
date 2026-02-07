using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Staff
{
    public int StaffId { get; set; }

    public int PersonId { get; set; }

    public int? UserId { get; set; }

    public int TeamId { get; set; }

    public string Position { get; set; } = null!;

    public string Department { get; set; } = null!;

    public DateOnly HireDate { get; set; }

    public bool IsCoach { get; set; }

    public virtual ICollection<Arenabooking> Arenabookings { get; set; } = new List<Arenabooking>();

    public virtual ICollection<Coachspecialization> Coachspecializations { get; set; } = new List<Coachspecialization>();

    public virtual ICollection<Medicalrecord> Medicalrecords { get; set; } = new List<Medicalrecord>();

    public virtual Person Person { get; set; } = null!;

    public virtual Team Team { get; set; } = null!;

    public virtual ICollection<Training> Training { get; set; } = new List<Training>();

    public virtual User? User { get; set; }
}
