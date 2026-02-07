using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Medicalrecordsstatus
{
    public int StatusId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Medicalrecord> Medicalrecords { get; set; } = new List<Medicalrecord>();
}
