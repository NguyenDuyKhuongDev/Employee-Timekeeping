using System;
using System.Collections.Generic;

namespace FinalPRN221.Models;

public partial class Attendance
{
    public int AttendanceId { get; set; }

    public string EmployeeId { get; set; } = null!;

    public DateTime AttendanceDate { get; set; }

    public int StatusId { get; set; }

    public string? Notes { get; set; }

    public string? ApprovedBy { get; set; }

    public bool? IsApproved { get; set; }

    public virtual ICollection<CheckInOutTime> CheckInOutTimes { get; set; } = new List<CheckInOutTime>();
    public virtual AttendanceStatus Status { get; set; } = null!;
    public virtual ApplicationUser Employee { get; set; }
}