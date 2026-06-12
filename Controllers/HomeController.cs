using System.Diagnostics;
using CRM.Data;
using CRM.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRM.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _logger = logger;
            _context = context;
            _userManager = userManager;
        }


        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            // Get user's todos
            var todos = await _context.Todos
                .Where(t => t.UserId == userId)
                .ToListAsync();

            // ?? Get counts from database
            var employeeCount = await _context.Employeedetails.CountAsync();
            var customerCount = await _context.Customers.CountAsync();

            // Pass counts to view
            ViewBag.EmployeeCount = employeeCount;
            ViewBag.CustomerCount = customerCount;
            return View(todos);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        [HttpPost]
        public async Task<IActionResult> Add(Todo model)
        {
            var userId = _userManager.GetUserId(User);

            if (string.IsNullOrWhiteSpace(model.Text))
            {
                return RedirectToAction("Index");
            }

            var todo = new Todo
            {
                Text = model.Text,
                IsCompleted = false,
                CreatedAt = DateTime.Now,
                UserId = userId
            };

            _context.Todos.Add(todo);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var todo = await _context.Todos.FindAsync(id);

            if (todo == null)
            {
                return NotFound();
            }

            _context.Todos.Remove(todo);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> MarkCompleted(int id)
        {
            var todo = await _context.Todos.FindAsync(id);
            if (todo != null && !todo.IsCompleted)
            {
                todo.IsCompleted = true;
                todo.CompletedAt = DateTime.Now;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }
    }
}
