using AMJN_JSS.Contracts.Serices;
using AMJN_JSS.Interface.Repositories;
using AMJN_JSS.Interface.Services;
using AMJN_JSS.Models.DTOs;
using AMJN_JSS.Models.Entities;

namespace AMJN_JSS.Implementation.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJamaatRepository _jamaatRepository;
        private readonly IIdentityService _identityService;

        public UserService(IUserRepository userRepository, IIdentityService identityService, IJamaatRepository jamaatRepository)
        {
            _userRepository = userRepository;
            _jamaatRepository = jamaatRepository;
            _identityService = identityService;
        }

        public async Task<BaseResponse<User>> RegisterAsync(User user, string password)
        {
            var existingUser = await _userRepository.GetByEmailAsync(user.Email);
            if (existingUser != null)
            {
                return new BaseResponse<User> { Status = false, Message = "Email already in use." };
            }

            var passwordValidation = ValidatePassword(password);
            if (!passwordValidation.Status)
            {
                return passwordValidation;
            }

            user.Role = "Member";
            user.PasswordHash = _identityService.GetPasswordHash(password);

            await _userRepository.AddAsync(user);
            var result = await _userRepository.SaveChangesAsync();

            return new BaseResponse<User>
            {
                Status = result,
                Message = result ? "Registration successful!" : "Error saving user.",
                Data = result ? user : null
            };
        }

        private BaseResponse<User> ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
            {
                return new BaseResponse<User> { Status = false, Message = "Password must be at least 8 characters long." };
            }
            if (!password.Any(char.IsUpper))
            {
                return new BaseResponse<User> { Status = false, Message = "Password must contain at least one uppercase letter." };
            }
            if (!password.Any(char.IsLower))
            {
                return new BaseResponse<User> { Status = false, Message = "Password must contain at least one lowercase letter." };
            }
            if (!password.Any(char.IsDigit))
            {
                return new BaseResponse<User> { Status = false, Message = "Password must contain at least one digit." };
            }
            if (!password.Any(ch => !char.IsLetterOrDigit(ch)))
            {
                return new BaseResponse<User> { Status = false, Message = "Password must contain at least one special character." };
            }

            return new BaseResponse<User> { Status = true };
        }

        public async Task<BaseResponse<User>> LoginAsync(string email, string password)
        {
            var user = await _userRepository.GetByEmailAsync(email);

            if (user == null || !_identityService.VerifyPassword(user.PasswordHash, password))
            {
                return new BaseResponse<User> { Status = false, Message = "Invalid email or password." };
            }

            return new BaseResponse<User>
            {
                Status = true,
                Message = $"Welcome back, {user.FullName}!",
                Data = user
            };
        }

        public async Task<BaseResponse<IEnumerable<Jamaat>>> GetJamaatsAsync()
        {
            var jamaats = await _jamaatRepository.GetAllAsync();
            return new BaseResponse<IEnumerable<Jamaat>>
            {
                Status = true,
                Data = jamaats,
                Message = "Jamaats loaded."
            };
        }
    }
}
