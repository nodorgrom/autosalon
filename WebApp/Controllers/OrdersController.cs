using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using WebApp.Data;
using WebApp.Models;

namespace WebApp.Controllers
{
    [Authorize(Roles = "Admin")]
    public class OrdersController : Controller
    {
        private readonly ApplicationDbContext _context;

        public OrdersController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // .Include — это SQL JOIN. Тянем данные из связанных таблиц
            var orders = await _context.Orders
                .Include(o => o.Car)
                .Include(o => o.Client)
                .ToListAsync();
            return View(orders);
        }
    }
}

