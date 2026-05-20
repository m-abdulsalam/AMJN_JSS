

namespace AMJN_JSS.Models.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public  string Email { get; set; }
        public  string PasswordHash { get; set; }  
        public  string Role { get; set; }  
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public int JamaatId { get; set; }
        public virtual Jamaat MyJamaat { get; set; }
        public virtual ICollection<DonationRequest> CreatedRequests { get; set; }
    }

}
