using AMJN_JSS.JSSDBContext;
using AMJN_JSS.Models.Entities;
using AMJN_JSS.Repositories.Implementations;
using AMJN_JSS.Interface.Repositories;
using Microsoft.EntityFrameworkCore;

namespace AMJN_JSS.Implementation.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(JSSContext context) : base(context) { }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _dbSet.FirstOrDefaultAsync(u => u.Email == email);
        }
    }
}