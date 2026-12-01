using GymSystem.Contexts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace GymSystem.Controllers
{
   
    public class PlanController : Controller
    {
        GymDbContext context = new GymDbContext();
        public async Task<IActionResult> Index()
        {
            var plans =await  context.Plans.AsNoTracking().ToListAsync();
            return View(plans);
        }
    }
}
