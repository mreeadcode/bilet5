using System.Diagnostics;
using System.Threading.Tasks;
using bilet5.DAL;
using bilet5.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace bilet5.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            List<Speaker> speakers = await _context.Speakers.ToListAsync();
            return View(speakers);
        }

        
    }
}
