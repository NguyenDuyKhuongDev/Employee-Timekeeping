using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinalPRN221.Migrations
{
    /// <inheritdoc />
    public partial class UpdateLeaveTypeColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Attendance_AbsentReason",
                table: "Attendance");

            migrationBuilder.DropTable(
                name: "AbsentReason");

            migrationBuilder.AddColumn<float>(
                name: "bonusAmount",
                table: "AttendanceStatus",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<float>(
                name: "fineAmount",
                table: "AttendanceStatus",
                type: "real",
                nullable: false,
                defaultValue: 0f);

            migrationBuilder.AddColumn<bool>(
                name: "isLimitedLeave",
                table: "AttendanceStatus",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "isPaidLeave",
                table: "AttendanceStatus",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<bool>(
                name: "isPenalized",
                table: "AttendanceStatus",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<int>(
                name: "leaveDayLimitInYear",
                table: "AttendanceStatus",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CheckOutTime",
                table: "Attendance",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime(0)",
                oldPrecision: 0);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CheckInTime",
                table: "Attendance",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime(0)",
                oldPrecision: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "bonusAmount",
                table: "AttendanceStatus");

            migrationBuilder.DropColumn(
                name: "fineAmount",
                table: "AttendanceStatus");

            migrationBuilder.DropColumn(
                name: "isLimitedLeave",
                table: "AttendanceStatus");

            migrationBuilder.DropColumn(
                name: "isPaidLeave",
                table: "AttendanceStatus");

            migrationBuilder.DropColumn(
                name: "isPenalized",
                table: "AttendanceStatus");

            migrationBuilder.DropColumn(
                name: "leaveDayLimitInYear",
                table: "AttendanceStatus");

            migrationBuilder.AddColumn<string>(
                name: "EmployeeID1",
                table: "PayRoll",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CheckOutTime",
                table: "Attendance",
                type: "datetime(0)",
                precision: 0,
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CheckInTime",
                table: "Attendance",
                type: "datetime(0)",
                precision: 0,
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<string>(
                name: "EmployeeID1",
                table: "Attendance",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "AbsentReason",
                columns: table => new
                {
                    ID = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AbsentReason", x => x.ID);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Attendance_AbsentReasonID",
                table: "Attendance",
                column: "AbsentReasonID");

            migrationBuilder.AddForeignKey(
                name: "FK_Attendance_AbsentReason",
                table: "Attendance",
                column: "AbsentReasonID",
                principalTable: "AbsentReason",
                principalColumn: "ID");
        }
    }
}