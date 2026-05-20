

namespace AMJN_JSS.Models.Entities
{
    public class Jamaat
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string Location { get; set; }
        public virtual ICollection<User> Members { get; set; }
        public virtual ICollection<DonationRequest> DonationRequests { get; set; }
    }
}
