using ASMNT.Dtos;
using ASMNT.Server.Entities;
using ASMNT.Server.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ASMNT.Server.Services.Student
{
    public interface IStudentService
    {
        Task<VwStudentDashboard> GetDashboardData(string uid);
        Task<List<SpecialitiesInfo>> GetSpecialitiesList();
        Task<List<EpaInfo>> GetSpecialitiesQList(int? universityId);
        Task<SpecialitiesInfo> GetSpecialitiesById(int Id);
        Task<List<UniversityInfoDto>> GetUniversityInfoList();
    }


    public class StudentService : BaseService, IStudentService
    {
        private readonly IVwStudentDashboardRepository _vwStudentDashboardRepository;
        private readonly ISpecialitiesInfoRepository _specialitiesInfoRepository;
        private readonly IEpaInfoRepository _epaInfoRepository;
        private readonly IConfiguration _configuration;
        private readonly IUniversityInfoRepository  _universityInfoRepository;
        public StudentService(IVwStudentDashboardRepository vwStudentDashboardRepository,
            ISpecialitiesInfoRepository specialitiesInfoRepository, IEpaInfoRepository epaInfoRepository,
            IConfiguration configuration,IUniversityInfoRepository universityInfoRepository)
        {
            _vwStudentDashboardRepository = vwStudentDashboardRepository;
            _specialitiesInfoRepository=specialitiesInfoRepository;
            _epaInfoRepository = epaInfoRepository;
            _configuration = configuration;
            _universityInfoRepository = universityInfoRepository;
        }
        public async Task<VwStudentDashboard> GetDashboardData(string uid)
        {
            var item = await _vwStudentDashboardRepository.Query().Where(x=>x.StudentId == uid).FirstOrDefaultAsync();
            return item;
        }
        public async Task<List<SpecialitiesInfo>> GetSpecialitiesList()
        {
            var item = await _specialitiesInfoRepository.Query().ToListAsync();
            return item;
        }
        public async Task<SpecialitiesInfo> GetSpecialitiesById(int Id)
        {
            var item = await _specialitiesInfoRepository.Query().Where(x => x.SpecialitiesId == Id).FirstOrDefaultAsync();
            return item;
        }
        public async Task<List<EpaInfo>> GetSpecialitiesQList(int? universityId)
        {
            var item = await _epaInfoRepository.Query().Where(x=>x.UniversityId == universityId).ToListAsync();
            return item;
        }

        public async Task<List<UniversityInfoDto>> GetUniversityInfoList()
        {
            var item = await _universityInfoRepository.Query().Select(x=>new UniversityInfoDto() { UniversityId = x.UniverisityId, UniversityName = x.UniversityName }).ToListAsync();
            return item;
        }
    }
    
}
