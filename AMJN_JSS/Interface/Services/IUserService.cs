using AMJN_JSS.Models.DTOs;
using AMJN_JSS.Models.Entities;

namespace AMJN_JSS.Interface.Services
{
    public interface IUserService
    {
        Task<BaseResponse<User>> RegisterAsync(User user, string password);
        Task<BaseResponse<User>> LoginAsync(string email, string password);
        Task<BaseResponse<IEnumerable<Jamaat>>> GetJamaatsAsync();
    }
}
