using System;
using System.Collections.Generic;

namespace FinalPRN221.Models;

public partial class AttendanceStatus
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public float BonusAmount { get; set; }

    public float FineAmount { get; set; }

    public bool IsLimitedLeave { get; set; }

    public bool IsPaidLeave { get; set; }

    public bool IsPenalized { get; set; }

    public int LeaveDayLimitInYear { get; set; }

    public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
}
