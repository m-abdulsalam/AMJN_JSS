using AMJN_JSS.Interface.Services;
using AMJN_JSS.Models.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace AMJN_JSS.Controllers
{
    [Authorize]
    public class DonationController(IMemberRequestService services) : Controller
    {
        private readonly IMemberRequestService _memberService = services ?? throw new ArgumentNullException(nameof(services));

        public async Task<IActionResult> Index()
        {

            var jamaatClaim = User.FindFirst("JamaatId")?.Value;
            if (string.IsNullOrEmpty(jamaatClaim)) return RedirectToAction("Login", "Account");

            int userJamaatId = int.Parse(jamaatClaim);
            ViewBag.UserJamaatId = userJamaatId;

            var response = await _memberService.GetVisibleRequestsAsync(userJamaatId);
            return View(response.Data);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DonationRequest request)
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var jamaatIdClaim = User.FindFirst("JamaatId")?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || string.IsNullOrEmpty(jamaatIdClaim))
            {
                return RedirectToAction("Login", "Account");
            }

            int parsedUserId = int.Parse(userIdClaim);

            request.UserId = parsedUserId;
            request.CreatedByUserId = parsedUserId;
            request.JamaatId = int.Parse(jamaatIdClaim);

            request.Status = DonationRequest.RequestStatus.Pending;
            request.DateCreated = DateTime.Now;

            try
            {
                var response = await _memberService.SubmitNewRequestAsync(request);
                if (response.Status)
                {
                    TempData["Message"] = "Jazakallah! Your request has been submitted for approval.";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError("", response.Message);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Submission failed: " + ex.Message);
            }

            return View(request);
        }

        [HttpGet]
        public async Task<IActionResult> Donate(int id)
        {
            var request = await _memberService.GetRequestByIdAsync(id);

            if (request == null)
            {
                TempData["Error"] = "The donation request could not be found.";
                return RedirectToAction("Index");
            }

            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!string.IsNullOrEmpty(userIdClaim))
            {
                int currentUserId = int.Parse(userIdClaim);

                if (request.CreatedByUserId == currentUserId)
                {
                    TempData["Message"] = "Integrity Policy: You cannot contribute to your own support request.";
                    return RedirectToAction("Index");
                }
            }

            return View(request);
        }
        public async Task<IActionResult> MyRequests()
        {
            var userIdClaim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim)) return RedirectToAction("Login", "Account");

            int userId = int.Parse(userIdClaim);

            var response = await _memberService.GetMyRequestsAsync(userId);

            if (response == null || !response.Status)
            {
                TempData["Error"] = response?.Message ?? "Unable to load requests.";
                return RedirectToAction("Index");
            }

            return View(response.Data);
        }

    }
    
}

