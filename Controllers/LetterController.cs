using CRM.Data;
using CRM.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

public class LetterController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public LetterController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet]
 
    //[HttpGet("/Letter")]
    public async Task<IActionResult> Index(string status = "current")
    {
        var user = await _userManager.GetUserAsync(User);

        if (user?.CompanyId == null)
            return Unauthorized();

        var query = _context.Letters
            .Include(l => l.User) // ✅ Include related User data
            .Where(l => l.CompanyId == user.CompanyId); // ✅ Filter by company

        if (status == "archive")
            query = query.Where(l => l.IsPrinted == true);
        else
            query = query.Where(l => l.IsPrinted == false || l.IsPrinted == null); // default to current

        var letters = await query.ToListAsync();
        return View(letters);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Letter model)
    {
        var user = await _userManager.GetUserAsync(User);

        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        model.CreatedOn = DateTime.UtcNow;
        model.CreatedBy = user?.Id;
        model.CompanyId = user?.CompanyId;

        _context.Letters.Add(model);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index", new { status = Request.Query["status"].ToString() });
    }

    [HttpPost]
    public async Task<IActionResult> Edit(Letter model)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var existingLetter = await _context.Letters.FindAsync(model.Id);

        if (existingLetter == null)
            return NotFound();

        existingLetter.Title = model.Title;
        existingLetter.Description = model.Description;
        existingLetter.UpdatedOn = DateTime.UtcNow;
        existingLetter.UpdatedBy = (await _userManager.GetUserAsync(User))?.Id;

        await _context.SaveChangesAsync();

        return RedirectToAction("Index", new { status = Request.Query["status"].ToString() });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var letter = await _context.Letters.FindAsync(id);

        if (letter == null)
            return NotFound();

        _context.Letters.Remove(letter);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index", new { status = Request.Query["status"].ToString() });
    }

    [HttpPost]
    public async Task<IActionResult> DeleteSelected(List<int> selectedIds)
    {
        if (selectedIds == null || !selectedIds.Any())
            return RedirectToAction("Index");

        var lettersToDelete = await _context.Letters
            .Where(l => selectedIds.Contains(l.Id))
            .ToListAsync();

        _context.Letters.RemoveRange(lettersToDelete);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index");
    }

    [HttpPost]
    public async Task<IActionResult> MarkAsPrinted(List<int> ids)
    {
        if (ids == null || ids.Count == 0)
            return BadRequest("No letters selected");

        var letters = await _context.Letters
            .Where(l => ids.Contains(l.Id))
            .ToListAsync();

        foreach (var letter in letters)
        {
            letter.IsPrinted = true;
            

        }

        await _context.SaveChangesAsync();

        return Ok();
    }

}
