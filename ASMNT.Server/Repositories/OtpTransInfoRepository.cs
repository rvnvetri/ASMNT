using ASMNT.Server.Entities;

namespace ASMNT.Server.Repositories
{
    public interface IOtpTransInfoRepository : IBaseRepository<OtpTransInfo, long>
    {

    }
    public class OtpTransInfoRepository(ApplicationDbContext dbContext) : BaseRepository<OtpTransInfo, long>(dbContext), IOtpTransInfoRepository
    {

    }
}
