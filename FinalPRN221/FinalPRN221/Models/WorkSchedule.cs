using System;
using System.Collections.Generic;

namespace FinalPRN221.Models;

public partial class WorkSchedule
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;
    public DateTime StartTime { get; set; }

    public DateTime EndTime { get; set; }

    public virtual ICollection<Employee_WorkSchedule>? EmployeeWorkSchedules { get; set; }
}