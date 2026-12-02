using GymManagementSystem.Contexts;
using GymManagementSystem.Entities;
using GymManagementSystem.Repositories.Contract;
using GymManagementSystem.Repositries;
using GymManagementSystem.Services.Contract;
using GymManagementSystem.ViewModels.PlanVMs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    public class PlanController:Controller
    {
        private readonly IPlanService _planService;

        // Problem of S:
        //private GymContext dbContext = new GymContext();

        //Problem of DIP:
        //private PlanRepository planRepository = new PlanRepository();

        // Problem of IOC -> Solve using DI
        //private IPlanRepository planRepository = new PlanRepository();
        public PlanController(IPlanService planService,IMemebershipRepository memebershipRepository)
        {
            this._planService = planService;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {

            var plansViewModels = await _planService.GetAllPlansAsync();
            return View(plansViewModels);

        }

        

        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct)
        {
            var planToUpdate = await _planService.GetPlanToUpdateAsync(id, ct);

            if(planToUpdate is null)
            {
                TempData["ErrorMessage"] = "plan cannot be updated";
                return RedirectToAction(nameof(Index));
            }

            return View(planToUpdate);
        }

        // Action Filter: Specific for certaion operation
        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel updatedPlan, CancellationToken ct)
        {
            // Model Validation
            if (!ModelState.IsValid)
            {
                return View(updatedPlan);
            }

            var isUpdated = await _planService.UpdatePlanAsync(id, updatedPlan, ct);
            
            if (isUpdated) {

                TempData["SuccessMessage"] = "Your Plan updated successfully";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError("", "Plan cannot be updated successfully");
                return View(updatedPlan);
            }


        }
        public IActionResult IndexTest()
        {
            /* View Overloads
             * View with same Action name :Views/Plan/IndexTes.cshtml
             * View("viewName") : Views/Plan/viewName.cshtml
             * View(model) : Views/Plan/IndexTest.cshtml "Accept data"
             * View("viewName",modle) : Views/Plan/viewName.cshtml "Accept data"
             
             */
            return View();
        }
    }
}
