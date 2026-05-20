using AMJN_JSS.Interface.Repositories;
using AMJN_JSS.JSSDBContext;
using AMJN_JSS.Models.Entities;
using AMJN_JSS.Repositories.Implementations;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace AMJN_JSS.Implementation.Repositories
{
    public class DonationRequestRepository : BaseRepository<DonationRequest>, IDonationRequestRepository
    {
        public DonationRequestRepository(JSSContext context) : base(context) { }
        public new async Task<IEnumerable<DonationRequest>> GetWhereAsync(Expression<Func<DonationRequest, bool>> predicate)
        {
            return await _dbSet
                     .Include(r => r.OriginatingJamaat)
                     .Include(r => r.User)
                     .Where(predicate)
                     .ToListAsync();
        }
    }
}