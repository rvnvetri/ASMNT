
using ASMNT.Server.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ASMNT.Server.Entities
{
    public partial class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<ClinicalSiteInfo> ClinicalSiteInfo { get; set; }

        public virtual DbSet<EpaInfo> EpaInfo { get; set; }

        public virtual DbSet<EpaPerformanceInfo> EpaPerformanceInfo { get; set; }

        public virtual DbSet<InstituteInfo> InstituteInfo { get; set; }

        public virtual DbSet<PerformanceLevelInfo> PerformanceLevelInfo { get; set; }

        public virtual DbSet<RankInfo> RankInfo { get; set; }

        public virtual DbSet<ScheduleInfo> ScheduleInfo { get; set; }

        public virtual DbSet<SpecialitiesInfo> SpecialitiesInfo { get; set; }

        public virtual DbSet<StateInfo> StateInfo { get; set; }

        public virtual DbSet<StudentScheduleInfo> StudentScheduleInfo { get; set; }

        public virtual DbSet<UniversityInfo> UniversityInfo { get; set; }

        public virtual DbSet<VwAdminDashboard> VwAdminDashboard { get; set; }

        public virtual DbSet<VwPerformanceListByUniversity> VwPerformanceListByUniversity { get; set; }

        public virtual DbSet<VwStaffDashboard> VwStaffDashboard { get; set; }

        public virtual DbSet<VwStudentDashboard> VwStudentDashboard { get; set; }

        public virtual DbSet<OtpTransInfo> OtpTransInfo { get; set; }

        public virtual DbSet<AssessmentEntryInfo> AssessmentEntryInfo { get; set; }
    }

}
