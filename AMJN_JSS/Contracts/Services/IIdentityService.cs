namespace AMJN_JSS.Contracts.Serices
{
    public interface IIdentityService
    {
        public string GetPasswordHash(string password, string salt = null!);
        bool VerifyPassword(string hashedPassword, string providedPassword); 
    }
}