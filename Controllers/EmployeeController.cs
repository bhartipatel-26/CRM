using CRM.Data;
using CRM.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

public class EmployeeController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public EmployeeController(ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    [HttpGet]
    public async Task<IActionResult> Employee()
    {
        var userId = _userManager.GetUserId(User);
        var currentUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == userId);
        if (currentUser == null || currentUser.CompanyId == null) return NotFound();
        ViewBag.CompanyId = currentUser.CompanyId;

        // Get current user's role
        var currentUserRoles = await _userManager.GetRolesAsync(currentUser);
        var currentRole = currentUserRoles.FirstOrDefault();
        ViewBag.CurrentUserRole = currentRole;

        List<Employeedetail> employees;

        if (currentRole == "Supervisor")
        {
            // For Supervisor: Show only Employees (exclude other Supervisors and Admins)
            employees = await _context.Employeedetails
                .Include(e => e.ApplicationUser)
                .Where(e => e.ApplicationUser != null &&
                            e.ApplicationUser.CompanyId == currentUser.CompanyId &&
                            e.ApplicationUser.UserType.ToLower() == "employee")
                .ToListAsync();

            // Additional filtering to exclude users with Supervisor or Admin roles
            var filteredEmployees = new List<Employeedetail>();
            foreach (var emp in employees)
            {
                var user = await _userManager.FindByIdAsync(emp.UserId);
                if (user != null)
                {
                    var roles = await _userManager.GetRolesAsync(user);
                    // Only include users who have "Employee" role (not Supervisor or Admin)
                    if (roles.Contains("Employee") && !roles.Contains("Supervisor") && !roles.Contains("Admin"))
                    {
                        filteredEmployees.Add(emp);
                    }
                }
            }
            employees = filteredEmployees;
        }
        else
        {
            // For Admin/Other roles: Show all employees (you can modify this logic as needed)
            employees = await _context.Employeedetails
                .Include(e => e.ApplicationUser)
                .Where(e => e.ApplicationUser != null &&
                            e.ApplicationUser.CompanyId == currentUser.CompanyId &&
                            e.ApplicationUser.UserType.ToLower() == "employee")
                .ToListAsync();
        }

        // Set role for each user (for display)
        foreach (var e in employees)
        {
            if (!string.IsNullOrEmpty(e.UserId))
            {
                var user = await _userManager.FindByIdAsync(e.UserId);
                if (user != null)
                {
                    var roles = await _userManager.GetRolesAsync(user);
                    ViewData[$"Role_{e.UserId}"] = roles.FirstOrDefault();
                }
            }
        }

        return View(employees);
    }


    [HttpPost]
    public async Task<IActionResult> AddEmployee(Employeedetail model)
    {
        if (!ModelState.IsValid)
            return Json(new { success = false, errors = new[] { "Invalid form data" } });

        var companyId = Request.Form["CompanyId"];
        var selectedRole = Request.Form["Role"]; // 👈 Get role from dropdown

        var newUser = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FullName = $"{model.FirstName} {model.LastName}",
            UserType = "Employee",
            CompanyId = int.TryParse(companyId, out var cid) ? cid : null
        };

        var createUserResult = await _userManager.CreateAsync(newUser, model.Password);
        if (!createUserResult.Succeeded)
        {
            return Json(new
            {
                success = false,
                errors = createUserResult.Errors.Select(e => e.Description)
            });
        }

        // ✅ Assign role to user (no role column in Employeedetail)
        if (!string.IsNullOrEmpty(selectedRole))
        {
            if (!await _roleManager.RoleExistsAsync(selectedRole))
                await _roleManager.CreateAsync(new IdentityRole(selectedRole));

            await _userManager.AddToRoleAsync(newUser, selectedRole);
        }

        // ✅ Save Employeedetail (link to ApplicationUser by UserId)
        model.UserId = newUser.Id;
        model.Createdby = (await _userManager.GetUserAsync(User))?.UserName ?? "System";
        model.Createdon = DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss");
        model.Updatedby = model.Createdby;
        model.Updatedon = model.Createdon;

        _context.Employeedetails.Add(model);
        await _context.SaveChangesAsync();

        return Json(new { success = true });
    }

    [HttpGet]
    public async Task<IActionResult> UpdateEmployee(string userId)
    {
        if (string.IsNullOrEmpty(userId))
        {
            return Json(new { success = false, message = "UserId is required." });
        }

        var employee = await _context.Employeedetails
            .FirstOrDefaultAsync(e => e.UserId == userId);

        if (employee == null)
        {
            return Json(new { success = false, message = "Employee not found." });
        }

        // Return only the fields needed for update
        var data = new
        {
            employee.UserId,
            employee.FirstName,
            employee.LastName,
            employee.Mobileno,
            DOB = employee.DOB?.ToString("yyyy-MM-dd"),
            employee.City,
            employee.State,
            employee.Countary,
            employee.ZipCode,
            employee.Email
        };

        return Json(new { success = true, data });
    }



    [HttpPost]
    public async Task<IActionResult> UpdateEmployee(Employeedetail model)
    {


        var existingEmployee = await _context.Employeedetails
            .FirstOrDefaultAsync(e => e.UserId == model.UserId);

        if (existingEmployee == null)
        {
            return Json(new { success = false, message = "Employee not found." });
        }

        // ✅ Only update allowed fields (do NOT touch CreatedBy, CreatedOn, Password)
        existingEmployee.FirstName = model.FirstName;
        existingEmployee.LastName = model.LastName;
        existingEmployee.Mobileno = model.Mobileno;
        existingEmployee.DOB = model.DOB;
        existingEmployee.City = model.City;
        existingEmployee.State = model.State;
        existingEmployee.Countary = model.Countary;
        existingEmployee.ZipCode = model.ZipCode;
        existingEmployee.Email = model.Email;

        try
        {
            await _context.SaveChangesAsync();
            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = "Error saving data: " + ex.Message });
        }
    }


    [HttpPost]
    public async Task<IActionResult> DeleteEmployee(string userId)
    {
        var employee = await _context.Employeedetails.FirstOrDefaultAsync(e => e.UserId == userId);

        if (employee == null)
        {
            return NotFound();
        }

        _context.Employeedetails.Remove(employee);
        await _context.SaveChangesAsync();

        return Ok(); // Return success status for AJAX
    }

    [HttpGet]
    public async Task<IActionResult> EmployeeDashboard()
    {
        var userId = _userManager.GetUserId(User);
        var todos = await _context.Todos
            .Where(t => t.UserId == userId)
            .ToListAsync();

        return View(todos); // Will look for Views/Todo/Dashboard.cshtml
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

        return RedirectToAction("EmployeeDashboard");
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

        return RedirectToAction("EmployeeDashboard");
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
        return RedirectToAction("EmployeeDashboard");
    }
}












