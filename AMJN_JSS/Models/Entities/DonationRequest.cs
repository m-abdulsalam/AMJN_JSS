using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AMJN_JSS.Models.Entities
{
    public class DonationRequest
    {
        public enum RequestStatus
        {
            Pending,
            Approved,
            Rejected,
            Completed
        }

        public int Id { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
     
        [Column(TypeName = "decimal(18,2)")]

        public decimal Amount { get; set; }

        public string BankName { get; set; } = string.Empty;

        public string AccountNumber { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;

        public RequestStatus Status { get; set; } = RequestStatus.Pending;
        public bool IsVisibleGlobally { get; set; } = false;
        public DateTime DateCreated { get; set; } = DateTime.UtcNow;

        public int UserId { get; set; }
        public virtual User? User { get; set; }

        public int CreatedByUserId { get; set; }
        public virtual User? Creator { get; set; }

        public int JamaatId { get; set; }
        public virtual Jamaat? OriginatingJamaat { get; set; }
    }
}