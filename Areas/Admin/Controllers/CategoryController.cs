using Microsoft.AspNetCore.Mvc;
using NewProject.Data;

namespace NewProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class CategoryController : Controller
    {
        private readonly AppDbContext _context;

        public CategoryController(AppDbContext context)
        {
            _context=context;
        }

        public IActionResult Index()
        {
            return View(_context.Categories.ToList());
        }
    }
}
