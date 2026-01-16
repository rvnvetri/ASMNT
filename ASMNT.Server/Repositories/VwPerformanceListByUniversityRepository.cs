
using ASMNT.Server.Entities;

namespace ASMNT.Server.Repositories
{
    public interface IVwPerformanceListByUniversityRepository : IBaseRepository<VwPerformanceListByUniversity, int>
    {
        
    }
    public class VwPerformanceListByUniversityRepository(ApplicationDbContext dbContext) : BaseRepository<VwPerformanceListByUniversity, int>(dbContext), IVwPerformanceListByUniversityRepository
    {
        
    }
}