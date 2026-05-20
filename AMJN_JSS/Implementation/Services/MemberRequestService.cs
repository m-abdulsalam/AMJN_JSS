using AMJN_JSS.Interface.Repositories;
using AMJN_JSS.Interface.Services;
using AMJN_JSS.Models.DTOs;
using AMJN_JSS.Models.Entities;
using AMJN_JSS.JSSDBContext;
using Microsoft.EntityFrameworkCore;

namespace AMJN_JSS.Implementation.Services
{
    public class MemberRequestService : IMemberRequestService
    {
        private readonly IDonationRequestRepository _repo;
        private readonly JSSContext _context;

        public MemberRequestService(IDonationRequestRepository repo, JSSContext context)
        {
            _repo = repo;
            _context = context;
        }

        public async Task<BaseResponse> SubmitNewRequestAsync(DonationRequest request)
        {
            request.Status = DonationRequest.RequestStatus.Pending;
            await _repo.AddAsync(request);
            var result = await _repo.SaveChangesAsync();

            return new BaseResponse
            {
                Status = result,
                Message = result ? "Request submitted successfully for approval." : "Failed to submit request."
            };
        }

        public async Task<BaseResponse<IEnumerable<DonationRequest>>> GetVisibleRequestsAsync(int jamaatId)
        {
            var visible = await _repo.GetWhereAsync(r =>
                r.Status == DonationRequest.RequestStatus.Approved &&
                (r.JamaatId == jamaatId || r.IsVisibleGlobally));

            return new BaseResponse<IEnumerable<DonationRequest>>
            {
                Status = true,
                Data = visible
            };
        }

        public async Task<BaseResponse<IEnumerable<DonationRequest>>> GetMyRequestsAsync(int userId)
        {
            try
            {
                var myRequest = await _repo.GetWhereAsync(r => r.CreatedByUserId == userId);
                return new BaseResponse<IEnumerable<DonationRequest>>
                {
                    Status = true,
                    Message = "Your requests retrieved successfully.",
                    Data = myRequest.OrderByDescending(r => r.DateCreated)
                };
            }
            catch (Exception ex)
            { 
                return new BaseResponse<IEnumerable<DonationRequest>>
                {
                    Status = false,
                    Message = $"Failed to retrieve your requests: {ex.Message}",
                    Data = null
                };
            }
        }

        public async Task<DonationRequest?> GetRequestByIdAsync(int id)
        {
            try
            {
                return await _context.DonationRequests
                    .Include(r => r.OriginatingJamaat)
                    .FirstOrDefaultAsync(r => r.Id == id);
            }
            catch (Exception)
            {
                return null;
            }
        }

        public async Task<BaseResponse<IEnumerable<DonationRequest>>> GetMemberDashboardRequestsAsync(int userId)
        {
            try
            {
                var myRequest = await _repo.GetWhereAsync(r => r.UserId == userId);
                return new BaseResponse<IEnumerable<DonationRequest>>
                {
                    Status = true,
                    Message = "Your dashboard requests retrieved successfully.",
                    Data = myRequest.OrderByDescending(r => r.DateCreated)
                };
            }
            catch (Exception) 
            {
                return new BaseResponse<IEnumerable<DonationRequest>>
                {
                    Status = false,
                    Message = "Failed to retrieve your dashboard requests.",
                    Data = null
                };
            }
        }
    }
}
