using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using WebApp.Data;

namespace WebApp.Controllers
{
    [Authorize]
    public class ClientsController : Controller
    {
        private readonly ApplicationDbContext _context;
        public ClientsController(ApplicationDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            var clients = await _context.Clients.OrderBy(c => c.Fio).ToListAsync();
            return View(clients);
        }
    }
}

