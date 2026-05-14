using Microsoft.AspNetCore.Mvc;
using NewProject.Data;

namespace NewProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class SliderController : Controller
    {
        private readonly AppDbContext _context;

        public SliderController(AppDbContext context)
        {
            _context=context;
        }

        public IActionResult Index()
        {
            return View(_context.Sliders.ToList());
        }
    }
}
