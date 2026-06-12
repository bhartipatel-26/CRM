using CRM.Data;
using CRM.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CRM.Controllers
{
    public class CompanyController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CompanyController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // Load partial view for company
        public async Task<IActionResult> LoadCompanyPartial()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user?.CompanyId == null)
            {
                return PartialView("_CompanyPartial", new CompanyViewModel { NewCompany = new Company() });
            }

            var existingCompany = await _context.Companys
                .FirstOrDefaultAsync(c => c.Id == user.CompanyId);

            var model = new CompanyViewModel
            {
                NewCompany = existingCompany ?? new Company()
            };

            return PartialView("_CompanyPartial", model);
        }


        [HttpPost]
        public async Task<IActionResult> AddCompany(CompanyViewModel model, IFormFile logoFile)
        {
            try
            {
                var user = await _userManager.GetUserAsync(User);

                Company company = await _context.Companys.FindAsync(model.NewCompany.Id);

                if (company == null)
                {
                    // Create new company
                    company = new Company
                    {
                        CompanyName = model.NewCompany.CompanyName,
                        Email = model.NewCompany.Email,
                        Address = model.NewCompany.Address,
                        City = model.NewCompany.City,
                        State = model.NewCompany.State,
                        ZipCode = model.NewCompany.ZipCode,
                        WebsiteURL = model.NewCompany.WebsiteURL,
                        Phoneno = model.NewCompany.Phoneno,
                        eCompany = model.NewCompany.eCompany,
                        CreatedOn = DateTime.UtcNow,
                        CreatedBy = user?.Id
                    };

                    // Upload logo if provided
                    if (logoFile != null && logoFile.Length > 0)
                    {
                        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                        Directory.CreateDirectory(uploadsFolder);
                        var uniqueFileName = Guid.NewGuid() + Path.GetExtension(logoFile.FileName);
                        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await logoFile.CopyToAsync(stream);
                        }

                        company.Logo = "/uploads/" + uniqueFileName;
                    }

                    _context.Companys.Add(company);
                }
                else
                {
                    // Update existing company
                    company.Email = model.NewCompany.Email;
                    company.Address = model.NewCompany.Address;
                    company.City = model.NewCompany.City;
                    company.State = model.NewCompany.State;
                    company.ZipCode = model.NewCompany.ZipCode;
                    company.WebsiteURL = model.NewCompany.WebsiteURL;
                    company.Phoneno = model.NewCompany.Phoneno;
                    company.eCompany = model.NewCompany.eCompany;
                    company.UpdateOn = DateTime.UtcNow;
                    company.UpdateBy = user?.Id;

                    if (logoFile != null && logoFile.Length > 0)
                    {
                        var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
                        Directory.CreateDirectory(uploadsFolder);
                        var uniqueFileName = Guid.NewGuid() + Path.GetExtension(logoFile.FileName);
                        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await logoFile.CopyToAsync(stream);
                        }

                        company.Logo = "/uploads/" + uniqueFileName;
                    }
                }

                // ✅ Save changes to DB
                await _context.SaveChangesAsync();

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }
    }
}

