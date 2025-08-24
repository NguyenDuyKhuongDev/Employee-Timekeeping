namespace FinalPRN221.Constants
{
    public static class AttendanceStatusConstants
    {
        public const int Present = 23; // đã chấm công
        public const int FullWork = 6; // Làm việc đầy đủ
        public const int OvertimeWeekday = 7; // Làm thêm ca (ngày thường)
        public const int BusinessTrip = 8; // Công tác
        public const int Training = 9; // Đi học nghiệp vụ, đào tạo
        public const int AnnualLeave = 10; // Nghỉ phép năm
        public const int HolidayLeave = 11; // Nghỉ lễ, tết
        public const int SickLeaveWithInsurance = 12; // Nghỉ ốm có bảo hiểm
        public const int OvertimeWeekend = 13; // Làm thêm ca (ngày nghỉ)
        public const int OvertimeHoliday = 14; // Làm thêm ca (ngày lễ)
        public const int MaternityLeave = 15; // Nghỉ thai sản
        public const int SpecialLeave = 16; // Nghỉ kết hôn, tang chế, con kết hôn
        public const int SickLeaveWithoutInsurance = 17; // Nghỉ ốm không bảo hiểm
        public const int UnpaidLeave = 18; // Nghỉ không lương tự nguyện
        public const int LateOrEarlyLeave = 19; // Đi muộn / Về sớm
        public const int UnexcusedLeave = 20; // Nghỉ không lý do
        public const int DisasterOrEpidemicLeave = 21; // Nghỉ do thiên tai, dịch bệnh
        public const int CompensatoryLeave = 22; // Nghỉ bù
    }
}