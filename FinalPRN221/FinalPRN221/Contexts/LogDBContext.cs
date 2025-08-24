using System;
using System.Collections.Generic;
using FinalPRN221.Models;
using Microsoft.EntityFrameworkCore;

namespace FinalPRN221.Contexts;

public partial class LogDBContext : DbContext
{
    public LogDBContext(DbContextOptions<LogDBContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Log> Logs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Log>(entity =>
        {
            entity.Property(e => e.TimeStamp).HasColumnType("datetime");
        });
    }
}