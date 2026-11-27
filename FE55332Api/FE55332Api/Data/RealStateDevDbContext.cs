using System;
using System.Collections.Generic;
using FE55332Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace FE55332Api.Data;

public partial class RealStateDevDbContext : DbContext
{
    public RealStateDevDbContext()
    {
    }

    public RealStateDevDbContext(DbContextOptions<RealStateDevDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<LeaseContract> LeaseContracts { get; set; }

    public virtual DbSet<Property> Properties { get; set; }

    public virtual DbSet<UserInfo> UserInfos { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=RealStateDevDbContext");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<LeaseContract>(entity =>
        {
            entity.HasKey(e => e.Number);

            entity.ToTable("LeaseContract");

            entity.Property(e => e.CommencementDate).HasColumnType("datetime");
            entity.Property(e => e.CurrentContractStatus).HasMaxLength(50);
        });

        modelBuilder.Entity<Property>(entity =>
        {
            entity.HasKey(e => e.Code);

            entity.ToTable("Property");

            entity.Property(e => e.EstateName).HasMaxLength(250);
            entity.Property(e => e.LeaseContract).HasMaxLength(250);
            entity.Property(e => e.LocationAddress).HasMaxLength(250);
        });

        modelBuilder.Entity<UserInfo>(entity =>
        {
            entity.HasKey(e => e.UserName);

            entity.ToTable("UserInfo");

            entity.Property(e => e.UserName).HasMaxLength(250);
            entity.Property(e => e.Fullname).HasMaxLength(250);
            entity.Property(e => e.Password).HasMaxLength(50);
            entity.Property(e => e.Role).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
