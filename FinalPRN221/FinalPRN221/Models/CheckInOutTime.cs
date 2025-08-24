using System;
using System.Collections.Generic;

namespace FinalPRN221.Models;

public partial class CheckInOutTime
{
    public int Id { get; set; }

    public int AttendanceId { get; set; }

    public DateTime CheckInTime { get; set; }

    public DateTime? CheckOutTime { get; set; }

    public virtual Attendance Attendance { get; set; } = null!;
}
