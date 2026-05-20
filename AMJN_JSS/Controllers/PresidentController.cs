using AMJN_JSS.Implementation.Services;

using AMJN_JSS.Interface.Services;
using AMJN_JSS.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AMJN_JSS.Controllers
{
    [Authorize(Roles = "JamaatPresident")] 
    public class PresidentController : Controller
    {
        private readonly IPresidentRequestService _presidentService;

        public PresidentController(IPresidentRequestService presidentService)
        {
            _presidentService = presidentService;
        }

         
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var jamaatIdClaim = User.FindFirst("JamaatId")?.Value;

            if (string.IsNullOrEmpty(jamaatIdClaim))
                return RedirectToAction("Logout", "Account");

            int jamaatId = int.Parse(jamaatIdClaim);

            var pendingResponse = await _presidentService.GetPendingRequestsAsync(jamaatId);
            var approvedResponse = await _presidentService.GetApprovedRequestsAsync(jamaatId);

            if (!pendingResponse.Status)
            {
                ViewBag.Error = pendingResponse.Message ?? "An unexpected error occurred.";
                return View(new List<DonationRequest>());
            }

            ViewData["ApprovedRequests"] = approvedResponse.Data ?? new List<DonationRequest>();

            return View(pendingResponse.Data);
        }

        [HttpPost]
        public async Task<IActionResult> Approve(int requestId)
        {
            var response = await _presidentService.ApproveRequestAsync(requestId);

            TempData["Message"] = response.Message;
            TempData["Success"] = response.Status;

            return RedirectToAction(nameof(Index));
        }
         
        [HttpPost]
        public async Task<IActionResult> ShareGlobally(int requestId)
        {
            var response = await _presidentService.ShareGloballyAsync(requestId);

            TempData["Message"] = response.Message;
            TempData["Success"] = response.Status;

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Reject(int requestId)
        {
            var response = await _presidentService.RejectRequestAsync(requestId);

            TempData["Message"] = response.Message;
            TempData["Success"] = response.Status;

            return RedirectToAction(nameof(Index));
        }
        [Authorize(Roles = "JamaatPresident")]
        [HttpPost]
        public async Task<IActionResult> Delete(int requestId)
        {
            var response = await _presidentService.DeleteRequestAsync(requestId);
            TempData["Message"] = response.Message;
            return RedirectToAction(nameof(Index)); 
        }
        [HttpGet]
        public async Task<IActionResult> Members()
        {
            var jamaatIdClaim = User.FindFirst("JamaatId")?.Value;

            if (string.IsNullOrEmpty(jamaatIdClaim))
                return RedirectToAction("Logout", "Account");

            int jamaatId = int.Parse(jamaatIdClaim);

            var response = await _presidentService.GetMembersByJamaatAsync(jamaatId);

            if (!response.Status)
            {
                TempData["Message"] = response.Message;
                return RedirectToAction(nameof(Index));
            }

            return View(response.Data);  
        }
        [HttpPost]
        public async Task<IActionResult> DeleteMember(string memberId)
        {
            var response = await _presidentService.DeleteMemberAsync(memberId);

            TempData["Message"] = response.Message;
            TempData["Success"] = response.Status;

            return RedirectToAction(nameof(Members));
        }
    }
}