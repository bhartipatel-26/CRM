using CRM.Data;
using CRM.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRM.Controllers
{
    [Authorize]
    public class AuthorizeController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AuthorizeController(ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            _context = context;
            _userManager = userManager;
            _signInManager = signInManager;
        }

        [Authorize(Roles = "User")]
        public IActionResult UserDashboard()
        {
            return View();
        }

        [Authorize(Roles = "Employee")]
        public IActionResult EmployeeDashboard()
        {
            return View();
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> AddProfile()
        {
            var user = await _userManager.GetUserAsync(User);

            // Check if profile exists
            var existingProfile = await _context.UserDetails
                .FirstOrDefaultAsync(x => x.UserId == user.Id);

            var model = existingProfile ?? new UserDetail
            {
                UserId = user.Id,
                Email = user.Email,
                Mobileno = user.PhoneNumber
            };

            return View(model);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> AddProfile(UserDetail model)
        {
            var user = await _userManager.GetUserAsync(User);
            model.UserId = user.Id;

            var existingProfile = await _context.UserDetails.FirstOrDefaultAsync(x => x.UserId == user.Id);

            if (existingProfile != null)
            {
                existingProfile.FirstName = model.FirstName;
                existingProfile.LastName = model.LastName;
                existingProfile.DOB = model.DOB;
                existingProfile.SSN = model.SSN;
                existingProfile.Countary = model.Countary;
                existingProfile.City = model.City;
                existingProfile.State = model.State;
                existingProfile.ZipCode = model.ZipCode;
                existingProfile.Mobileno = model.Mobileno;
                existingProfile.Officeno = model.Officeno;
                existingProfile.OrganizationDate = model.OrganizationDate;
                existingProfile.Profile  = model.Profile;

                _context.Update(existingProfile);
            }
            else
            {
                model.Email = user.Email;
                model.Mobileno = user.PhoneNumber;
                _context.Add(model);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("UserDashboard");
        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Login", "Login"); 
        }

        public IActionResult Index()
        {
            return View();
        }
    }
}
