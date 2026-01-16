using ASMNT.Dtos;
using ASMNT.Server.Entities;
using ASMNT.Server.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ASMNT.Server.Services.Staff
{
    public interface IStaffService
    {
        Task<VwStaffDashboard> GetDashboardData();
        Task<int> CreateOtpData(OtpTransInfoDto model);
        Task<List<VwPerformanceListByUniversity>> PerformanceLevelListByEpaId(int epaId);

        Task<int> CreatePerformanceEntry(AssessmentEntryInfoDto model);
    }


    public class StaffService : BaseService, IStaffService
    {
        private readonly IVwStaffDashboardRepository _vwStaffDashboardRepository;
        private readonly IConfiguration _configuration;
        private readonly IOtpTransInfoRepository _otpTransInfoRepository;
        private readonly IVwPerformanceListByUniversityRepository _vwPerformanceListByUniversityRepository;
        private readonly IAssessmentEntryInfoRepository _assessmentEntryInfoRepository;
        public StaffService(IVwStaffDashboardRepository vwStaffDashboardRepository, 
            IOtpTransInfoRepository otpTransInfoRepository, IConfiguration configuration, 
            IVwPerformanceListByUniversityRepository vwPerformanceListByUniversityRepository, 
            IAssessmentEntryInfoRepository assessmentEntryInfoRepository)
        {
            _vwStaffDashboardRepository = vwStaffDashboardRepository;
            _otpTransInfoRepository = otpTransInfoRepository;
            _configuration = configuration;
            _vwPerformanceListByUniversityRepository = vwPerformanceListByUniversityRepository;
            _assessmentEntryInfoRepository = assessmentEntryInfoRepository;
        }
        public async Task<VwStaffDashboard> GetDashboardData()
        {
            var item = await _vwStaffDashboardRepository.Query().FirstOrDefaultAsync();
            return item;
        }

        public async Task<int> CreateOtpData(OtpTransInfoDto  model)
        {
            OtpTransInfo otpTransInfo = new OtpTransInfo();
            otpTransInfo.SpecialitiesId = model.SpecialitiesId;
            otpTransInfo.PhoneNumber = model.PhoneNumber;
            otpTransInfo.EpaInfoId = model.EpaInfoId;
            otpTransInfo.CreatedOn = DateTime.Now;
            await _otpTransInfoRepository.Add(otpTransInfo);
           await _otpTransInfoRepository.SaveChangesAsync();
            //_otpTransInfoRepository.
            //var item = await _vwStaffDashboardRepository.Query().FirstOrDefaultAsync();
            return 0;
        }


        public async Task<List<VwPerformanceListByUniversity>> PerformanceLevelListByEpaId(int epaId)
        {
            return await _vwPerformanceListByUniversityRepository.Query().Where(x => x.EpaInfoId == epaId).ToListAsync();            
            
        }

        public async Task<int> CreatePerformanceEntry(AssessmentEntryInfoDto model)
        {
            var entity = new AssessmentEntryInfo();
            entity.PerformanceLevelInfoId = model.PerformanceLevelInfoId;
            entity.SpecialitiesId = model.SpecialitiesId;
            entity.EpaInfoId = model.EpaInfoId;
            entity.RankInfoId = model.RankInfoId;
            entity.StudentId = model.StudentId;
            entity.FacultyOTP = model.FacultyOTP;
            entity.FacultyComments = model.FacultyComments;
            entity.CreatedOn = DateTime.Now;

            await _assessmentEntryInfoRepository.Add(entity);
            await _assessmentEntryInfoRepository.SaveChangesAsync();
            return 0;
        }

    }    
}
