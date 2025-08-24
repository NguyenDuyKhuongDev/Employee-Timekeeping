using FinalPRN221.Models;

namespace FinalPRN221.Models;

public class Employee_WorkSchedule
{
    public string EmployeeId { get; set; }
    public virtual ApplicationUser Employee { get; set; }

    public int WorkScheduleId { get; set; }
    public virtual WorkSchedule WorkSchedule { get; set; }
}