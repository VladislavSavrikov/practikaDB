using System;
using System.Collections.Generic;

namespace hockeyСlub.Models;

public partial class Medicalrecord
{
    public int RecordId { get; set; }

    public int PlayerId { get; set; }

    public DateOnly ExamDate { get; set; }

    public string? Diagnosis { get; set; }

    public string? Recommendations { get; set; }

    public int StatusId { get; set; }

    public int DoctorId { get; set; }

    public string? InjurySeverity { get; set; }

    public DateOnly? ExpectedRecoveryDate { get; set; }

    public virtual Staff Doctor { get; set; } = null!;

    public virtual Player Player { get; set; } = null!;

    public virtual Medicalrecordsstatus Status { get; set; } = null!;
}
