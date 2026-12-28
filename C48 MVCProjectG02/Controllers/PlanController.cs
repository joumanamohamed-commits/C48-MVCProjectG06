using C48_MVCProjectG02.Contexts;
using C48_MVCProjectG02.Repositories.Interfaces;
using C48_MVCProjectG02.Services.Interfaces;
using C48_MVCProjectG02.ViewModels;
using C48_MVCProjectG02.ViewModels.Plans;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace C48_MVCProjectG02.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planService;

        public PlanController(IPlanService planService)
        {
            _planService = planService;
        }

        public async Task<IActionResult>Index()
        {
            var plans = await _planService.GetAllPlansAsync();
            return View(plans);
        }
        #region Edit
        #region Get
        [HttpGet]
        public async Task<IActionResult>Edit(int id,CancellationToken ct)
        {
            var plan = await _planService.GetPlanToUpdateAsync(id, ct);
            if(plan is null)
            {
                TempData["ErrorMessage"] = "This Plan Can not Be Edited";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);




        }
        #endregion
        #region Post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id,UpdateViewModel updatedplan,
            CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(updatedplan);
            var result = await _planService.UpdatePlanAsync(id, updatedplan, ct);
            if(result)
            {
                TempData["SuccessMessage"] = "Plan Updated Sucessfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Plan Failed To Update");
                return View(updatedplan);
            }

        }
        #endregion
        #endregion
        public async Task<IActionResult>ToggleStatus(int id,CancellationToken ct)
        {
            var result = await _planService.ToggleActivationAsync(id, ct);
            if(result)
            {
                TempData["SuccessMessage"] = "Plan Status Changed";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed To Change Plan Status";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
