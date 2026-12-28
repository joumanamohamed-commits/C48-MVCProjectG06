using C48_MVCProjectG02.Entities;
using System.Linq.Expressions;

namespace C48_MVCProjectG02.Repositories.Interfaces
{
    public interface IMemberRepository:IGenericRepository<Member>
    {

        Task<Member?> GetMemberWithCurrentOrUpComingMembershipAsync(int id, DateTime now, CancellationToken ct = default);



    }
}
