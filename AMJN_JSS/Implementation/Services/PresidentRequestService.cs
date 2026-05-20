using AMJN_JSS.Interface.Repositories;
using AMJN_JSS.Interface.Services;
using AMJN_JSS.JSSDBContext;
using AMJN_JSS.Models.DTOs;
using AMJN_JSS.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace AMJN_JSS.Implementation.Services
{
    public class PresidentRequestService : IPresidentRequestService
    {
        private readonly IDonationRequestRepository _repo;
        private readonly JSSContext _context;
        public PresidentRequestService(IDonationRequestRepository repo, JSSContext context)
        {
            _repo = repo;
            _context = context;
        }

        public async Task<BaseResponse<IEnumerable<DonationRequest>>> GetPendingRequestsAsync(int jamaatId)
        {
            var pending = await _repo.GetWhereAsync(r =>
         r.JamaatId == jamaatId &&
         r.Status == DonationRequest.RequestStatus.Pending);


            return new BaseResponse<IEnumerable<DonationRequest>>
            {
                Status = true,
                Message = "Pending requests loaded.",
                Data = pending.OrderByDescending(r => r.DateCreated)
            };
        }

        public async Task<BaseResponse> ApproveRequestAsync(int requestId)
        {
            var request = await _repo.GetByIdAsync(requestId);
            if (request == null)
                return new BaseResponse { Status = false, Message = "Request not found." };

            request.Status = DonationRequest.RequestStatus.Approved;
            _repo.Update(request);
            var result = await _repo.SaveChangesAsync();

            return new BaseResponse
            {
                Status = result,
                Message = result ? "Request approved." : "Database error during approval."
            };
        }

        public async Task<BaseResponse> ShareGloballyAsync(int requestId)
        {
            var request = await _repo.GetByIdAsync(requestId);
            if (request == null)
                return new BaseResponse { Status = false, Message = "Request not found." };

            if (request.Status != DonationRequest.RequestStatus.Approved)
                return new BaseResponse { Status = false, Message = "Must approve locally before sharing globally." };

            request.IsVisibleGlobally = true;
            _repo.Update(request);
            var result = await _repo.SaveChangesAsync();

            return new BaseResponse
            {
                Status = result,
                Message = result ? "Request shared with all other Jamaat Presidents." : "Sharing failed."
            };
        }
        public async Task<BaseResponse> RejectRequestAsync(int requestId)
        {
            var request = await _repo.GetByIdAsync(requestId);

            if (request == null)
                return new BaseResponse { Status = false, Message = "Request not found." };
 
            request.Status = DonationRequest.RequestStatus.Rejected;
            _repo.Update(request);
            var result = await _repo.SaveChangesAsync();

            return new BaseResponse
            {
                Status = result,
                Message = result ? "Request has been rejected." : "Error updating the request status."
            };
        }

        public async Task<BaseResponse<IEnumerable<DonationRequest>>> GetApprovedRequestsAsync(int jamaatId)
        {
            var approved = await _repo.GetWhereAsync(r =>
       r.JamaatId == jamaatId &&
       r.Status == DonationRequest.RequestStatus.Approved &&
       r.IsVisibleGlobally == false);

            return new BaseResponse<IEnumerable<DonationRequest>>
            {
                Status = true,
                Message = "Approved local requests loaded.",
                Data = approved.OrderByDescending(r => r.DateCreated)
            };
        }

        public async Task<BaseResponse<IEnumerable<DonationRequest>>> GetGlobalRequestsAsync(int myJamaatId)
        {
            var globalRequests = await _repo.GetWhereAsync(r =>
                r.JamaatId != myJamaatId &&
                r.IsVisibleGlobally == true);


            return new BaseResponse<IEnumerable<DonationRequest>>
            {
                Status = true,
                Message = "Global feed loaded.",
                Data = globalRequests.OrderByDescending(r => r.DateCreated)
            };
        }
        public async Task<BaseResponse> DeleteRequestAsync(int requestId)
        {
            var request = await _repo.GetByIdAsync(requestId);
            if (request == null)
            {
                return new BaseResponse { Status = false, Message = "Request not found." };
            }

            _repo.Delete(request); 
            var result = await _repo.SaveChangesAsync();

            return new BaseResponse
            {
                Status = result,
                Message = result ? "Request deleted successfully." : "Failed to delete request."
            };
        }

       
  public async Task<BaseResponse<IEnumerable<User>>> GetMembersByJamaatAsync(int jamaatId)
        {
            try
            {
                var members = await _context.Users
                    .Where(u => u.JamaatId == jamaatId)
                    .OrderBy(u => u.FullName)
                    .ToListAsync();

                return new BaseResponse<IEnumerable<User>>
                {
                    Status = true,
                    Message = "Members retrieved successfully.",
                    Data = members
                };
            }
            catch (Exception ex)
            {
                return new BaseResponse<IEnumerable<User>>
                {
                    Status = false,
                    Message = $"Error: {ex.Message}"
                };
            }
        }

       
            public async Task<BaseResponse<bool>> DeleteMemberAsync(string memberId)
        {
            try
            {
                var member = await _context.Users.FindAsync(memberId);
                if (member == null)
                {
                    return new BaseResponse<bool> { Status = false, Message = "Member not found." };
                }

                _context.Users.Remove(member);
                await _context.SaveChangesAsync();

                return new BaseResponse<bool> { Status = true, Message = "Member deleted successfully." };
            }
            catch (Exception ex)
            {
                return new BaseResponse<bool> { Status = false, Message = $"Error: {ex.Message}" };
            }
        }
    }
    }
    


