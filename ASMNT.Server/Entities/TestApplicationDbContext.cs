using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ASMNT.Server.Entities;

public partial class TestApplicationDbContext : DbContext
{
    public TestApplicationDbContext(DbContextOptions<TestApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AspNetRoleClaims> AspNetRoleClaims { get; set; }

    public virtual DbSet<AspNetRoles> AspNetRoles { get; set; }

    public virtual DbSet<AspNetUserClaims> AspNetUserClaims { get; set; }

    public virtual DbSet<AspNetUserLogins> AspNetUserLogins { get; set; }

    public virtual DbSet<AspNetUserTokens> AspNetUserTokens { get; set; }

    public virtual DbSet<AspNetUsers> AspNetUsers { get; set; }

    public virtual DbSet<AssessmentEntryInfo> AssessmentEntryInfo { get; set; }

    public virtual DbSet<ClinicalSiteInfo> ClinicalSiteInfo { get; set; }

    public virtual DbSet<EpaGroup> EpaGroup { get; set; }

    public virtual DbSet<EpaInfo> EpaInfo { get; set; }

    public virtual DbSet<EpaPerformanceInfo> EpaPerformanceInfo { get; set; }

    public virtual DbSet<FacultyInfo> FacultyInfo { get; set; }

    public virtual DbSet<InstituteInfo> InstituteInfo { get; set; }

    public virtual DbSet<OtpTransInfo> OtpTransInfo { get; set; }

    public virtual DbSet<PerformanceLevelInfo> PerformanceLevelInfo { get; set; }

    public virtual DbSet<RankInfo> RankInfo { get; set; }

    public virtual DbSet<ScheduleInfo> ScheduleInfo { get; set; }

    public virtual DbSet<ScheduleType> ScheduleType { get; set; }

    public virtual DbSet<SpecialitiesInfo> SpecialitiesInfo { get; set; }

    public virtual DbSet<StateInfo> StateInfo { get; set; }

    public virtual DbSet<StudentScheduleInfo> StudentScheduleInfo { get; set; }

    public virtual DbSet<UniversityInfo> UniversityInfo { get; set; }

    public virtual DbSet<VwAdminDashboard> VwAdminDashboard { get; set; }

    public virtual DbSet<VwAssessmentEntries> VwAssessmentEntries { get; set; }

    public virtual DbSet<VwPerformanceListByUniversity> VwPerformanceListByUniversity { get; set; }

    public virtual DbSet<VwSecheduleInfo> VwSecheduleInfo { get; set; }

    public virtual DbSet<VwStaffDashboard> VwStaffDashboard { get; set; }

    public virtual DbSet<VwStudentDashboard> VwStudentDashboard { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AspNetRoles>(entity =>
        {
            entity.HasIndex(e => e.NormalizedName, "RoleNameIndex")
                .IsUnique()
                .HasFilter("([NormalizedName] IS NOT NULL)");
        });

        modelBuilder.Entity<AspNetUsers>(entity =>
        {
            entity.HasIndex(e => e.NormalizedUserName, "UserNameIndex")
                .IsUnique()
                .HasFilter("([NormalizedUserName] IS NOT NULL)");

            entity.Property(e => e.CreatedAt).HasDefaultValueSql("(getutcdate())");
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasMany(d => d.Role).WithMany(p => p.User)
                .UsingEntity<Dictionary<string, object>>(
                    "AspNetUserRoles",
                    r => r.HasOne<AspNetRoles>().WithMany().HasForeignKey("RoleId"),
                    l => l.HasOne<AspNetUsers>().WithMany().HasForeignKey("UserId"),
                    j =>
                    {
                        j.HasKey("UserId", "RoleId");
                        j.HasIndex(new[] { "RoleId" }, "IX_AspNetUserRoles_RoleId");
                    });
        });

        modelBuilder.Entity<ClinicalSiteInfo>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<EpaGroup>(entity =>
        {
            entity.HasKey(e => e.EpaGroupId).HasName("PK_EpaGroupId");

            entity.Property(e => e.EpaGroupId).ValueGeneratedNever();
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<EpaInfo>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(false);

            entity.HasOne(d => d.University).WithMany(p => p.EpaInfo).HasConstraintName("FK_EpaInfo_UniversityInfo");
        });

        modelBuilder.Entity<EpaPerformanceInfo>(entity =>
        {
            entity.HasKey(e => e.EpaPerformanceInfoId).HasName("PK_EpaPerformanceLevelInfo");
        });

        modelBuilder.Entity<FacultyInfo>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<InstituteInfo>(entity =>
        {
            entity.Property(e => e.InstituteInfoId).ValueGeneratedNever();
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<PerformanceLevelInfo>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<RankInfo>(entity =>
        {
            entity.Property(e => e.RankInfoId).ValueGeneratedNever();
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<ScheduleInfo>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(d => d.ClinicalSiteInfo).WithMany(p => p.ScheduleInfo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ScheduleInfo_ClinicalSiteInfo");

            entity.HasOne(d => d.ScheduleType).WithMany(p => p.ScheduleInfo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ScheduleInfo_ScheduleType");

            entity.HasOne(d => d.Specialities).WithMany(p => p.ScheduleInfo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ScheduleInfo_SpecialitiesInfo");

            entity.HasOne(d => d.Univerisity).WithMany(p => p.ScheduleInfo)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_ScheduleInfo_UniversityInfo");
        });

        modelBuilder.Entity<ScheduleType>(entity =>
        {
            entity.Property(e => e.ScheduleTypeId).ValueGeneratedNever();
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<SpecialitiesInfo>(entity =>
        {
            entity.Property(e => e.SpecialitiesId).ValueGeneratedNever();
            entity.Property(e => e.IsActive).HasDefaultValue(true);
        });

        modelBuilder.Entity<StateInfo>(entity =>
        {
            entity.Property(e => e.StateId).ValueGeneratedNever();
        });

        modelBuilder.Entity<StudentScheduleInfo>(entity =>
        {
            entity.Property(e => e.IsActive).HasDefaultValue(true);
            entity.Property(e => e.ScheduleInfoId).IsFixedLength();
        });

        modelBuilder.Entity<VwAdminDashboard>(entity =>
        {
            entity.ToView("VwAdminDashboard");
        });

        modelBuilder.Entity<VwAssessmentEntries>(entity =>
        {
            entity.ToView("VwAssessmentEntries");
        });

        modelBuilder.Entity<VwPerformanceListByUniversity>(entity =>
        {
            entity.ToView("VwPerformanceListByUniversity");
        });

        modelBuilder.Entity<VwSecheduleInfo>(entity =>
        {
            entity.ToView("VwSecheduleInfo");

            entity.Property(e => e.ScheduleInfoId).IsFixedLength();
        });

        modelBuilder.Entity<VwStaffDashboard>(entity =>
        {
            entity.ToView("VwStaffDashboard");
        });

        modelBuilder.Entity<VwStudentDashboard>(entity =>
        {
            entity.ToView("VwStudentDashboard");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
