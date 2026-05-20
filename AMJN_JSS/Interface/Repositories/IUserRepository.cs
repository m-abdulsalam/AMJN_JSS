using AMJN_JSS.Models.Entities;

namespace AMJN_JSS.Interface.Repositories
{
        public interface IUserRepository : IBaseRepository<User>
        {
           public Task<User?> GetByEmailAsync(string email);
        }
    }