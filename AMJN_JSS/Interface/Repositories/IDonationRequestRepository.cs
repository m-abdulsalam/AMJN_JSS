using AMJN_JSS.Models.Entities;
using System.Linq.Expressions;

namespace AMJN_JSS.Interface.Repositories
{
    public interface IDonationRequestRepository : IBaseRepository<DonationRequest>
    {
        new Task<IEnumerable<DonationRequest>> GetWhereAsync(Expression<Func<DonationRequest, bool>> predicate);
        Task<DonationRequest> GetByIdAsync(int id);
        void Delete(DonationRequest request);
    }
}
