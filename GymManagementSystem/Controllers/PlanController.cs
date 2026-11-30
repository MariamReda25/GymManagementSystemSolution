using GymManagementSystem.Contexts;
using GymManagementSystem.Repositories.Contract;
using GymManagementSystem.Repositries;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    public class PlanController:Controller
    {

        // Problem of S:
        //private GymContext dbContext = new GymContext();

        //Problem of DIP:
        //private PlanRepository planRepository = new PlanRepository();

        // Problem of IOC -> Solve using DI
        //private IPlanRepository planRepository = new PlanRepository();
        private readonly IPlanRepository _planRepository;
        private readonly IMemebershipRepository _memberRepository;
        public PlanController(IPlanRepository planRepository,IMemebershipRepository memebershipRepository)
        {
            _planRepository = planRepository;
            _memberRepository = memebershipRepository;
        }
        public async Task<IActionResult> Index(CancellationToken ct)
        {

            var plans = await _planRepository.GetAllAsync();

            return View(plans);

        }

        #region ViewData - ViewBag

        #endregion

        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            // Bussiness Validation
            if(plan is null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "This plan cannot be updated because either not active or not found";
                return RedirectToAction(nameof(Index));
            }


            // Plan has Memberships "Retrive memberships with Id and Check EndDate"
            var hasActivememberships = await _memberRepository.AnyAsync(membership => membership.Id == id && membership.EndDate > DateTime.Now,ct);
            
            if(hasActivememberships)
            {
                TempData["ErrorMessage"] = "This plan cannot be edit because it has active memberships";
                return RedirectToAction(nameof(Index));
            }



            return View(plan);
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
