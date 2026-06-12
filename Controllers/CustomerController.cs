using CRM.Data;
using CRM.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRM.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CustomerController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: /Customer/Customer
        [HttpGet]
        public async Task<IActionResult> Customer()
        {
            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null || user.CompanyId == null)
            {
                return NotFound("User or company not found.");
            }
            var roles = await _userManager.GetRolesAsync(user);
            ViewBag.UserRole = roles.FirstOrDefault();

            var customers = await _context.Customers
                .Where(c => c.CompanyId == user.CompanyId)
                .ToListAsync();

            ViewBag.CompanyId = user.CompanyId;

            // ✅ Check for AJAX request
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
            {
                return PartialView("Customer", customers); // Render without layout
            }

            return View(customers); // Normal request (optional fallback)
        }


        // POST: /Customer/AddCustomer
        [HttpPost]
        public async Task<IActionResult> AddCustomer(Customer customer)
        {
            if (!ModelState.IsValid)
            {
                return Json(new { success = false, message = "Validation failed" });
            }

            var userId = _userManager.GetUserId(User);
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null || user.CompanyId == null)
            {
                return Json(new { success = false, message = "User or company not found." });
            }

            customer.CompanyId = user.CompanyId;
            customer.CreatedBy = userId;
            customer.CreatedOn = DateTime.Now;

            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Customer added successfully." });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteCustomer(int customerId)
        {
            var customer = await _context.Customers.FindAsync(customerId);

            if (customer == null)
            {
                return Json(new { success = false, message = "Customer not found." });
            }

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();

            return Json(new { success = true, message = "Customer deleted successfully." });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCustomer(Customer model)
        {
            var customer = await _context.Customers.FindAsync(model.Id);
            if (customer == null)
                return Json(new { success = false, message = "Customer not found." });

            // ✅ Get currently logged-in user ID
            var userId = _userManager.GetUserId(User);

            // ✅ Update fields
            customer.Name = model.Name;
            customer.Email = model.Email;
            customer.Phone = model.Phone;
            customer.Address = model.Address;
            customer.UpdatedOn = DateTime.Now;
            customer.UpdatedBy = userId; // ✅ set UpdatedBy

            await _context.SaveChangesAsync();
            return Json(new { success = true, message = "Customer updated successfully." });
        }

        [HttpPost]
        public async Task<IActionResult> FlagCustomer(int CustomerId, string Note)
        {
            var customer = await _context.Customers.FindAsync(CustomerId);
            if (customer == null)
                return Json(new { success = false, message = "Customer not found" });

            customer.FlagNote = Note;
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteFlag(int customerId)
        {
            var customer = await _context.Customers.FindAsync(customerId);
            if (customer == null)
                return Json(new { success = false, message = "Customer not found" });

            customer.FlagNote = null;
            await _context.SaveChangesAsync();

            return Json(new { success = true });
        }



    }
}
