using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace RESTAPICRUDMANUALAPP.Models;

public partial class CqrsContext : DbContext
{
    public CqrsContext()
    {
    }

    public CqrsContext(DbContextOptions<CqrsContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Coursemaster> Coursemasters { get; set; }

    public virtual DbSet<Employee> Employees { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=localhost;Initial Catalog=cqrs;Integrated Security=True;Encrypt=False;Trust Server Certificate=true;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Coursemaster>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__coursema__3213E83FDB217C23");

            entity.ToTable("coursemaster");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Coursename)
                .HasMaxLength(50)
                .HasColumnName("coursename");
            entity.Property(e => e.Duration).HasColumnName("duration");
            entity.Property(e => e.Modules)
                .HasMaxLength(100)
                .HasColumnName("modules");
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasKey(e => e.Employeeid).HasName("PK__employee__C135F5E977469F1E");

            entity.ToTable("employee");

            entity.Property(e => e.Employeeid).HasColumnName("employeeid");
            entity.Property(e => e.Empdept)
                .HasMaxLength(50)
                .HasColumnName("empdept");
            entity.Property(e => e.Empname)
                .HasMaxLength(50)
                .HasColumnName("empname");
            entity.Property(e => e.Empsalary).HasColumnName("empsalary");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
