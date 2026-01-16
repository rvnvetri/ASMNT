
using ASMNT.Server.Entities;

namespace ASMNT.Server.Repositories
{
    public interface IEpaInfoRepository : IBaseRepository<EpaInfo, int>
    {
        IQueryable<EpaInfo> GetData();
    }
    public class EpaInfoRepository(ApplicationDbContext dbContext) : BaseRepository<EpaInfo, int>(dbContext), IEpaInfoRepository
    {
        public IQueryable<EpaInfo> GetData()
        {
            return Query().AsQueryable();
        }
    }
}