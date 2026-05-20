using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AMJN_JSS.Models.Entities
{
    public class Donation
    {
        [Key]
        public int Id { get; set; }
        public DateTime DonationDate { get; set; } = DateTime.UtcNow;
        public int DonationRequestId { get; set; } = 0;
        [ForeignKey("DonationRequestId")]
        public virtual DonationRequest DonationRequest { get; set; } = default!;
        public int DonorId { get; set; }
        [ForeignKey("DonorId")]
        public virtual User Donor { get; set; } = default!;
        public bool IsVerified { get; set; } = false;
    }
}