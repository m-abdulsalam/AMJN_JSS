using AMJN_JSS.Models.DTOs;
using AMJN_JSS.Models.Entities;

namespace AMJN_JSS.Interface.Services
{
    public interface IMemberRequestService
    {
        Task<BaseResponse> SubmitNewRequestAsync(DonationRequest request);
        Task<BaseResponse<IEnumerable<DonationRequest>>> GetVisibleRequestsAsync(int jamaatId);
        Task<BaseResponse<IEnumerable<DonationRequest>>> GetMyRequestsAsync(int userId);
        Task<DonationRequest?> GetRequestByIdAsync(int id);
        Task<BaseResponse<IEnumerable<DonationRequest>>> GetMemberDashboardRequestsAsync(int userId);
    
}
}
