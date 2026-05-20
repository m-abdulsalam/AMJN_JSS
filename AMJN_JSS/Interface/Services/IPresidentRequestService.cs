using AMJN_JSS.Models.DTOs;
using AMJN_JSS.Models.Entities;

namespace AMJN_JSS.Interface.Services
{
    public interface IPresidentRequestService
    {
        Task<BaseResponse<IEnumerable<DonationRequest>>> GetPendingRequestsAsync(int jamaatId);
        Task<BaseResponse<IEnumerable<DonationRequest>>> GetApprovedRequestsAsync(int jamaatId);
        Task<BaseResponse> ApproveRequestAsync(int requestId);
        Task<BaseResponse> ShareGloballyAsync(int requestId);
        Task<BaseResponse> RejectRequestAsync(int requestId);
        Task<BaseResponse> DeleteRequestAsync(int requestId);
        Task<BaseResponse<IEnumerable<User>>> GetMembersByJamaatAsync(int jamaatId);
        Task<BaseResponse<bool>> DeleteMemberAsync(string memberId);
        Task<BaseResponse<IEnumerable<DonationRequest>>> GetGlobalRequestsAsync(int myJamaatId);
    }
}
