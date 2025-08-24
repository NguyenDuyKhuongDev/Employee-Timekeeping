using FinalPRN221.Constants;
using FinalPRN221.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace FinalPRN221.Controllers
{
    public partial class DashBoardAttendanceController
    {
        public int ExecuteAttendanceStatus(DateTime checkInTime, DateTime checkOutTime, DateTime startTimeofWorkSchedule, DateTime EndTimeofWorkSchedule)
        {
            if (checkInTime - startTimeofWorkSchedule > TimeSpan.FromMinutes(5) ||
     EndTimeofWorkSchedule - checkOutTime > TimeSpan.FromMinutes(5))
            {
                return AttendanceStatusConstants.LateOrEarlyLeave;
            }
            return AttendanceStatusConstants.FullWork;
        }

        public async Task<WorkSchedule?> FindWorkScheduleByStartTime(string startTimeOfWorkSchedule)
        {
            try
            {
                // Lấy chỉ phần thời gian từ chuỗi (ví dụ: "12:00" từ "2025-03-26 12:00:00")
                var timePart = startTimeOfWorkSchedule.Substring(11, 5); // Lấy "HH:mm" từ vị trí 11
                var inputTime = TimeOnly.ParseExact(timePart, "HH:mm");

                var workSchedule = await _context.WorkSchedules
                    .FirstOrDefaultAsync(w =>
                        w.StartTime.Hour == inputTime.Hour &&
                        w.StartTime.Minute == inputTime.Minute);

                return workSchedule;
            }
            catch (FormatException)
            {
                return null;
            }
        }

        public async Task<Attendance?> FindAttendanceByStartTimeAndEmployeeId(string startTimeOfWorkSchedule, string employeeId)
        {
            try
            {
                TimeOnly inputTime;

                // Kiểm tra xem chuỗi có phải là datetime đầy đủ không (vd: "2025-03-26 12:00:00")
                if (startTimeOfWorkSchedule.Length > 8) // Giả sử chuỗi time chỉ có độ dài 5-8 ký tự (HH:mm hoặc HH:mm:ss)
                {
                    // Lấy phần thời gian từ chuỗi datetime (từ vị trí 11, lấy 5 ký tự)
                    var timePart = startTimeOfWorkSchedule.Substring(11, 5);
                    inputTime = TimeOnly.ParseExact(timePart, "HH:mm");
                }
                else
                {
                    // Parse trực tiếp nếu là chuỗi thời gian ngắn (HH:mm)
                    inputTime = TimeOnly.ParseExact(startTimeOfWorkSchedule, "HH:mm");
                }

                var attendance = await _context.Attendances
                    .Where(a => a.AttendanceDate.Hour == inputTime.Hour &&
                               a.AttendanceDate.Minute == inputTime.Minute &&
                               a.EmployeeId == employeeId)
                    .FirstOrDefaultAsync();

                return attendance;
            }
            catch (FormatException)
            {
                // Xử lý trường hợp định dạng không hợp lệ
                return null;
            }
        }

        public async Task<List<Attendance>?> FindAttendanceTodayByEmployeeId(string employeeId)
        {
            try
            {
                // Lấy ngày hôm nay (chỉ phần ngày, không có giờ phút)
                var today = DateTime.Now.Date;

                var attendance = await _context.Attendances
                    .Include(a => a.CheckInOutTimes)
                    .Where(a => a.CheckInOutTimes.All(c => c.CheckInTime.Date == today) &&
                               a.EmployeeId == employeeId)
                    .ToListAsync();

                return attendance;
            }
            catch (Exception ex)
            {
                // Có thể log lỗi ex ở đây nếu cần
                return null;
            }
        }

        public async Task<CheckInOutTime?> FindCheckInOutTimeByAttendanceId(int attendanceId)
        {
            var checkInOutTime = await _context.CheckInOutTimes.Where(c => c.AttendanceId == attendanceId).FirstOrDefaultAsync();

            return checkInOutTime;
        }

        private async Task<List<Employee_WorkSchedule>> GetEmployeeWorkSchedules()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return new List<Employee_WorkSchedule>();

            return await _context.EmployeeWorkSchedules
                .Include(w => w.WorkSchedule)
                .Where(e => e.EmployeeId == user.Id)
                .ToListAsync();
        }

        private async Task<IActionResult> ReloadDashBoardAttendance()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Index", "Home");

            var employeeWorkSchedule = await _context.EmployeeWorkSchedules
                .Include(w => w.WorkSchedule)
                .Where(e => e.EmployeeId == user.Id)
                .ToListAsync();
            List<int> CheckInOutButton = await ShowCheckInButton(user);
            ViewBag.CheckInOutButton = CheckInOutButton;
            return View("DashBoardAttendance", employeeWorkSchedule);
        }
    }
}