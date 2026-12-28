using C48_MVCProjectG02.Services.Interfaces;
using C48_MVCProjectG02.ViewModels.MemberShips;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore.Metadata;

namespace C48_MVCProjectG02.Controllers
{
    public class MembershipController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MembershipController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }
        #region Index
        public async Task<IActionResult> Index(CancellationToken ct)

        => View(await _membershipService.GetAllMembershipsAsync(ct));
        #endregion
        #region Create
        [HttpGet]
        public async Task<IActionResult> Create( int? memberId,CancellationToken ct)
        {
            await PopulateDropdownAsync(ct);
            return View(new CreateMembershipViewModel { MemberId=memberId??0,StartDate=DateTime.Today});
        }
        [HttpPost]
        public async Task<IActionResult>Create(CreateMembershipViewModel model, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                var result = await _membershipService.CreateMembershipAsync(model, ct);
                if(result)
                {
                    TempData["SuccessMessage"]= "Membership Created Successfully";
                    return RedirectToAction(nameof(Index));
                }
                ModelState.AddModelError(string.Empty, "Can Not Create This Membership");
            }
            await PopulateDropdownAsync(ct);
            return View(model);
        }
        #endregion
        #region Cancle
        [HttpPost]
        public async Task<IActionResult>Cancel(int membershipId, CancellationToken ct)
        {
            var result = await _membershipService.CancelMembershipAsync(membershipId, ct);
            if(result)
            {
                TempData["SuccessMessage"] = "Membership Cancelled";
            }
            else
            {
                TempData["ErrorMessage"] = "Can Not Cancel This Membership";
            }
            return RedirectToAction(nameof(Index));
        }
        #endregion

        private async Task PopulateDropdownAsync(CancellationToken ct)
        {
            ViewBag.Members =  new SelectList(await _membershipService.GetMembersForDropDownAsync(ct), "Id", "Name");
            ViewBag.Plans = new SelectList(await _membershipService.GetPlansForDropDownAsync(ct), "Id", "Name");
        }
    }
}
