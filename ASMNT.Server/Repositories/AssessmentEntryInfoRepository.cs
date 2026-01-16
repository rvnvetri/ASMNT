
using ASMNT.Server.Entities;

namespace ASMNT.Server.Repositories
{
    public interface IAssessmentEntryInfoRepository : IBaseRepository<AssessmentEntryInfo, long>
    {
        
    }
    public class AssessmentEntryInfoRepository(ApplicationDbContext dbContext) : BaseRepository<AssessmentEntryInfo, long>(dbContext), IAssessmentEntryInfoRepository
    {
        
    }
}