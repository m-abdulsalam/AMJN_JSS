using AMJN_JSS.Contracts.Serices;
using AMJN_JSS.Models.Entities;
using Microsoft.AspNetCore.Identity;

namespace AMJN_JSS.Identity
{
    public class IdentityService : IIdentityService
    {
        private readonly IPasswordHasher<User> _passwordHasher;
            public IdentityService (IPasswordHasher<User> passwordHasher)
            {
                _passwordHasher = passwordHasher;
        }
        public string GetPasswordHash(string password, string salt = null)// for creating account
        {
            if (string.IsNullOrEmpty(salt))
            {
                return _passwordHasher.HashPassword(new User(), password);
            }
            return _passwordHasher.HashPassword(new User(), $"{password} {salt}");
        }
        public bool VerifyPassword(string hashedPassword, string providedPassword)
        {
            var result = _passwordHasher.VerifyHashedPassword(new User(), hashedPassword, providedPassword);
            return result == PasswordVerificationResult.Success;
        }
    }
}
