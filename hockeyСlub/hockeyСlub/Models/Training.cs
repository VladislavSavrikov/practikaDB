using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Training
{
    public int TrainingId { get; set; }

    public int TeamId { get; set; }

    public DateOnly TrainingDate { get; set; }

    public TimeOnly TrainingTime { get; set; }

    public string TrainingType { get; set; } = null!;

    public string Location { get; set; } = null!;

    public int ResponsibleId { get; set; }

    public virtual Staff Responsible { get; set; } = null!;

    public virtual Team Team { get; set; } = null!;

    public virtual ICollection<Player> Players { get; set; } = new List<Player>();
}
