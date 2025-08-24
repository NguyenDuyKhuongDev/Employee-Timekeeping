using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using FinalPRN221.Models;

namespace FinalPRN221.Models;

public partial class ApplicationDBContext : IdentityDbContext<ApplicationUser>
{
    public ApplicationDBContext()
    {
    }

    public ApplicationDBContext(DbContextOptions<ApplicationDBContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Attendance> Attendances { get; set; }

    public virtual DbSet<AttendanceStatus> AttendanceStatuses { get; set; }

    public virtual DbSet<CheckInOutTime> CheckInOutTimes { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Employee_WorkSchedule> EmployeeWorkSchedules { get; set; }

    public virtual DbSet<PayRoll> PayRolls { get; set; }

    public virtual DbSet<PayrollStatus> PayrollStatuses { get; set; }

    public virtual DbSet<Position> Positions { get; set; }

    public virtual DbSet<WorkSchedule> WorkSchedules { get; set; }
    public DbSet<FinalPRN221.Models.Log> Logs { get; set; } = default!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Attendance>(entity =>
        {
            entity.ToTable("Attendance");

            entity.Property(e => e.EmployeeId).HasMaxLength(450);
            entity.Property(e => e.Notes).IsUnicode(false);

            entity.HasOne(d => d.Status).WithMany(p => p.Attendances)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Attendance_AttendanceStatus");

            entity.HasOne(d => d.Employee)
      .WithMany(u => u.Attendances)
      .HasForeignKey(d => d.EmployeeId)
      .OnDelete(DeleteBehavior.Cascade)
      .HasConstraintName("FK_Attendance_AspNetUsers");
        });

        modelBuilder.Entity<AttendanceStatus>(entity =>
        {
            entity.ToTable("AttendanceStatus");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.BonusAmount).HasColumnName("bonusAmount");
            entity.Property(e => e.FineAmount).HasColumnName("fineAmount");
            entity.Property(e => e.IsLimitedLeave).HasColumnName("isLimitedLeave");
            entity.Property(e => e.IsPaidLeave).HasColumnName("isPaidLeave");
            entity.Property(e => e.IsPenalized).HasColumnName("isPenalized");
            entity.Property(e => e.LeaveDayLimitInYear).HasColumnName("leaveDayLimitInYear");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<CheckInOutTime>(entity =>
        {
            entity.ToTable("CheckInOutTime");

            entity.HasIndex(e => e.AttendanceId, "IX_CheckInOutTime_AttendanceId");

            entity.HasOne(d => d.Attendance).WithMany(p => p.CheckInOutTimes).HasForeignKey(d => d.AttendanceId);
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.ToTable("Department");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Employee_WorkSchedule>(entity =>
        {
            entity.HasKey(e => new { e.EmployeeId, e.WorkScheduleId });

            entity.ToTable("Employee_WorkSchedule");

            entity.HasIndex(e => e.WorkScheduleId, "IX_Employee_WorkSchedule_WorkScheduleId");

            entity.HasOne(d => d.WorkSchedule)
            .WithMany(p => p.EmployeeWorkSchedules)
            .HasForeignKey(d => d.WorkScheduleId);

            entity.HasOne(d => d.Employee)
    .WithMany(p => p.EmployeeWorkSchedules)
    .HasForeignKey(d => d.EmployeeId);
        });

        modelBuilder.Entity<PayRoll>(entity =>
        {
            entity.ToTable("PayRoll");

            entity.Property(e => e.PayrollId).HasColumnName("PayrollID");
            entity.Property(e => e.Allowance).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.BasicSalary).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Bonus).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.EmployeeId)
                .HasMaxLength(450)
                .HasColumnName("EmployeeID");
            entity.Property(e => e.FineSalary).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Note).IsUnicode(false);
            entity.Property(e => e.OverTimePay).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.StatusId).HasColumnName("StatusID");
            entity.Property(e => e.UpdateBy).HasMaxLength(100);

            entity.HasOne(d => d.Status).WithMany(p => p.PayRolls)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PayRoll_PayrollStatus");

            entity.HasOne(d => d.Employee)
         .WithMany(u => u.Payrolls)
         .HasForeignKey(d => d.EmployeeId)
         .OnDelete(DeleteBehavior.Cascade)
         .HasConstraintName("FK_PayRoll_AspNetUsers");
        });

        modelBuilder.Entity<PayrollStatus>(entity =>
        {
            entity.ToTable("PayrollStatus");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Position>(entity =>
        {
            entity.ToTable("Position");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<WorkSchedule>(entity =>
        {
            entity.ToTable("WorkSchedule");
        });
    }
}