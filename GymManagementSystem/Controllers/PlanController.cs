using GymManagementSystem.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymManagementSystem.Controllers
{
    public class PlanController:Controller
    {

        private GymContext dbContext = new GymContext();
        public async Task<IActionResult> Index()
        {

            var plans = await dbContext.Plans.ToListAsync();

            return View(plans);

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
