using CRM.Data;
using CRM.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRM.Controllers
{
    public class RegisterController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ApplicationDbContext _context;
        public RegisterController(ApplicationDbContext context,
                                    UserManager<ApplicationUser> userManager,
                                  RoleManager<IdentityRole> roleManager,
                                  SignInManager<ApplicationUser> signInManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(Register model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // Check if the company exists
            var company = await _context.Companys
                .FirstOrDefaultAsync(c => c.CompanyName == model.CompanyName);

            if (company == null)
            {
                company = new Company { CompanyName = model.CompanyName };
                _context.Companys.Add(company);
                await _context.SaveChangesAsync();
            }

            // Create the user
            var user = new ApplicationUser
            {
                UserName = model.Email,
                UserType = model.Role,
                Email = model.Email,
                FullName = model.FullName,
                PhoneNumber = model.Phoneno,
                Company = company
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                // Create role if it doesn't exist
                if (!await _roleManager.RoleExistsAsync(model.Role))
                {
                    await _roleManager.CreateAsync(new IdentityRole(model.Role));
                }

                // Assign role
                await _userManager.AddToRoleAsync(user, model.Role);

                // ✅ Insert into Employeedetail if Role is "Employee"
                if (model.Role == "Employee")
                {
                    var employee = new Employeedetail
                    {
                        UserId = user.Id,
                        FirstName = model.FullName, // or parse if needed
                        Email = model.Email,
                        Mobileno = model.Phoneno,
                        Createdby = user.UserName,
                        Createdon = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                        Password = model.Password // Not recommended to store plain password!
                    };

                    _context.Employeedetails.Add(employee);
                    await _context.SaveChangesAsync();
                }

                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Login", "Login");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult CheckLoginStatus()
        {
            if (User.Identity.IsAuthenticated)
            {
                var email = User.Identity.Name; // User.Identity.Name will be the email for IdentityUser
                return Json(new { loggedIn = true, email = email });
            }
            else
            {
                return Json(new { loggedIn = false });
            }
        }
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync(); // Use SignOutAsync to sign out the user

            // Clear session (if you're using session storage)
            HttpContext.Session.Clear();

            // Redirect to Home Page after logout
            return RedirectToAction("Index", "Home");
        }
    }


}