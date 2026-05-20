using AMJN_JSS.Models.Entities;

namespace AMJN_JSS.Models.DTOs
{
    public class Request
    {
        public string MemberName { get; set; }
        public string Title { get; set; }
        public decimal Amount { get; set; }
        public DateTime DateRequested { get; set; }
        public int MemberId { get; set; }
        public User Member { get; set; }
    }
}
