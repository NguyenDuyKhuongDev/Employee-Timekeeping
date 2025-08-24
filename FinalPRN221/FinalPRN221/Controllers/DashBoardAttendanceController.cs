using FinalPRN221.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FinalPRN221.Constants;
using Microsoft.IdentityModel.Tokens;
using System.Globalization;

namespace FinalPRN221.Controllers
{
    public partial class DashBoardAttendanceController : Controller
    {
        private readonly ApplicationDBContext _context;
        public readonly UserManager<ApplicationUser> _userManager;

        public DashBoardAttendanceController(ApplicationDBContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Index", "Home");
            var userid = user.Id;
            var employeeWorkSchedule = await _context.EmployeeWorkSchedules.Include(w => w.WorkSchedule).Where(e => e.EmployeeId == userid).ToListAsync();
            List<int> CheckInOutButton = await ShowCheckInButton(user);

            ViewBag.CheckInOutButton = CheckInOutButton;
            /*   ViewBag.NghiOm = getdayLeaveTypeRemainById(user);*/

            return View("DashBoardAttendance", employeeWorkSchedule);
        }

        public async Task<IActionResult> CheckIn(string timeCheckIn, string StartTimeofWorkShcedule, string workScheduleId, string emp_workScheduleId)
        {
            if (timeCheckIn == null) return await ReloadDashBoardAttendance();
            Attendance attendance = new Attendance()
            {
                EmployeeId = _userManager.GetUserId(User),
                StatusId = AttendanceStatusConstants.Present,
                // haizz phai dung cai startdate cua workschedule de con truy xuat tim cai workschedule
                //Day cua truong nay thi dung de khi checkout se tim duoc attendance co ngay trung voi checkout day
                //phan gio va phut thi dung de xac dinh attendance nay thuoc workschedule nao
                AttendanceDate = DateTime.Parse(StartTimeofWorkShcedule)
            };
            _context.Attendances.Add(attendance);
            await _context.SaveChangesAsync();

            CheckInOutTime checkInOutTime = new CheckInOutTime()
            {
                CheckInTime = DateTime.Parse(timeCheckIn),
                AttendanceId = attendance.AttendanceId,
                CheckOutTime = null
            };
            if (attendance != null && checkInOutTime != null)
            {
                _context.CheckInOutTimes.Add(checkInOutTime);
                await _context.SaveChangesAsync();

                ViewBag.Error = "";
                return await ReloadDashBoardAttendance();
            }
            ViewBag.Error = "attendance or checkouttime is null";
            return await ReloadDashBoardAttendance();
        }

        //checkout se tim attendance dua tren starttime cua  workschedule va userid va ngay hien tai
        public async Task<IActionResult> CheckOut(string checkOutTime, string StartTimeofWorkShcedule)
        {
            if (string.IsNullOrEmpty(checkOutTime) || string.IsNullOrEmpty(StartTimeofWorkShcedule))
                return View("DashBoardAttendance", await GetEmployeeWorkSchedules());
            var user = await _userManager.GetUserAsync(User);
            var workSchedule = await FindWorkScheduleByStartTime(StartTimeofWorkShcedule);
            var attendance = await FindAttendanceByStartTimeAndEmployeeId(StartTimeofWorkShcedule, user.Id);
            if (attendance != null)
            {
                // tim bang checkin da check in truoc de cap nhat checkout
                var checkOutTime_DateTime = DateTime.ParseExact(checkOutTime, "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                var checkInOutTime = await FindCheckInOutTimeByAttendanceId(attendance.AttendanceId);
                if (checkInOutTime != null)
                {
                    checkInOutTime.CheckOutTime = checkOutTime_DateTime;
                    await _context.SaveChangesAsync();

                    ExecuteAttendanceStatus(checkInOutTime.CheckInTime, checkOutTime_DateTime, workSchedule.StartTime, workSchedule.EndTime);
                }
            }
            List<int> CheckInOutButton = await ShowCheckInButton(user);
            ViewBag.CheckInOutButton = CheckInOutButton;
            return View("DashBoardAttendance", await GetEmployeeWorkSchedules());
        }

        public async Task<List<int>?> ShowCheckInButton(ApplicationUser user)
        {
            // Lấy danh sách chấm công của user trong ngày hôm nay
            var attendancesOfUserToDay = await FindAttendanceTodayByEmployeeId(user.Id);
            if (!attendancesOfUserToDay.Any()) return new List<int>();

            // Lấy danh sách các ca làm việc của user
            var employeeWorkSchedules = await _context.EmployeeWorkSchedules
                .Include(e => e.WorkSchedule)
                .Where(e => e.EmployeeId == user.Id)
                .ToListAsync();

            if (!employeeWorkSchedules.Any()) return new List<int>();

            // Danh sách ca làm việc đã được check-in hôm nay
            List<int> employee_workScheduleCheckedTodayID = new List<int>();

            foreach (var empWorkSchedule in employeeWorkSchedules)
            {
                foreach (var attendance in attendancesOfUserToDay)
                {
                    var checkInOutTime = attendance.CheckInOutTimes?.FirstOrDefault(); // Chỉ lấy một phần tử đầu tiên
                    if (checkInOutTime != null &&
                        empWorkSchedule.WorkSchedule.StartTime.ToString("HH:mm") == attendance.AttendanceDate.ToString("HH:mm"))
                    {
                        employee_workScheduleCheckedTodayID.Add(empWorkSchedule.WorkScheduleId);
                    }
                }
            }

            return employee_workScheduleCheckedTodayID;
        }

        public int getdayLeaveTypeRemainById(ApplicationUser user, int attendanceStatusId)
        {
            var attendanceStatus = _context.AttendanceStatuses.Where(a => a.Id == attendanceStatusId).FirstOrDefault();
            if (!attendanceStatus.IsLimitedLeave) return -1;
            int totaldayLeaveLimitYear = attendanceStatus.LeaveDayLimitInYear;
            var dayUserLeave = _context.Attendances.Where(a => a.EmployeeId == user.Id && a.StatusId == attendanceStatusId).Count();
            return totaldayLeaveLimitYear - dayUserLeave;
        }
    }
}