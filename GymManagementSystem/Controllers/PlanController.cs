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

        [HttpGet]
        public async Task<IActionResult> Edit(int id,CancellationToken ct)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            if(plan is null || !plan.IsActive)
            {
                return RedirectToAction(nameof(Index));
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
