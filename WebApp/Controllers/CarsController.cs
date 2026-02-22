using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApp.Data;
using WebApp.Models;

namespace WebApp.Controllers
{
    public class CarsController : Controller
    {
        private readonly ApplicationDbContext _context;

        // КОНТЕКСТ БД через конструктор
        public CarsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Метод, который срабатывает при переходе на /Cars
        public async Task<IActionResult> Index()
        {
            // Получаем все записи из таблицы cars
            var cars = await _context.Cars.OrderBy(c => c.Brand).ToListAsync();
            
            // Отправляем список в View (Views/Cars/Index.cshtml)
            return View(cars);
        }
    }
}

