using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinalPRN221.Migrations
{
    /// <inheritdoc />
    public partial class AddAttendanceWorkSchedule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AbsentReasonID",
                table: "Attendance");

            migrationBuilder.DropColumn(
                name: "OverTimeHours",
                table: "Attendance");

            migrationBuilder.DropColumn(
                name: "WorkHours",
                table: "Attendance");

            migrationBuilder.RenameColumn(
                name: "StatusID",
                table: "Attendance",
                newName: "StatusId");

            migrationBuilder.RenameColumn(
                name: "EmployeeID",
                table: "Attendance",
                newName: "EmployeeId");

            migrationBuilder.RenameColumn(
                name: "AttendanceID",
                table: "Attendance",
                newName: "AttendanceId");

            migrationBuilder.CreateTable(
                name: "WorkSchedule",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    StartTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndTime = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkSchedule", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Attendance_WorkSchedule",
                columns: table => new
                {
                    AttendanceId = table.Column<int>(type: "int", nullable: false),
                    WorkScheduleId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attendance_WorkSchedule", x => new { x.AttendanceId, x.WorkScheduleId });
                    table.ForeignKey(
                        name: "FK_Attendance_WorkSchedule_Attendance_AttendanceId",
                        column: x => x.AttendanceId,
                        principalTable: "Attendance",
                        principalColumn: "AttendanceId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Attendance_WorkSchedule_WorkSchedule_WorkScheduleId",
                        column: x => x.WorkScheduleId,
                        principalTable: "WorkSchedule",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Attendance_WorkSchedule_WorkScheduleId",
                table: "Attendance_WorkSchedule",
                column: "WorkScheduleId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Attendance_WorkSchedule");

            migrationBuilder.DropTable(
                name: "WorkSchedule");

            migrationBuilder.RenameColumn(
                name: "StatusId",
                table: "Attendance",
                newName: "StatusID");

            migrationBuilder.RenameColumn(
                name: "EmployeeId",
                table: "Attendance",
                newName: "EmployeeID");

            migrationBuilder.RenameColumn(
                name: "AttendanceId",
                table: "Attendance",
                newName: "AttendanceID");

            migrationBuilder.AddColumn<int>(
                name: "AbsentReasonID",
                table: "Attendance",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<decimal>(
                name: "OverTimeHours",
                table: "Attendance",
                type: "decimal(2,2)",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "WorkHours",
                table: "Attendance",
                type: "decimal(2,2)",
                nullable: false,
                defaultValue: 0m);
        }
    }
}