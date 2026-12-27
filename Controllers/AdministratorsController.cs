
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wkdaventures_mirror.Models;
using wkdaventures_mirror.Data;

public class AdministratorsController : Controller
{
    private readonly WkdAdventuresContext _context;

    public AdministratorsController(WkdAdventuresContext context)
    {
        _context = context;
    }

    // GET: ADMINISTRATORS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Administrators.ToListAsync());
    }

    // GET: ADMINISTRATORS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var administrator = await _context.Administrators
            .FirstOrDefaultAsync(m => m.AdminID == id);
        if (administrator == null)
        {
            return NotFound();
        }

        return View(administrator);
    }

    // GET: ADMINISTRATORS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ADMINISTRATORS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("AdminID,Username,Email,PasswordHash")] Administrator administrator)
    {
        if (ModelState.IsValid)
        {
            _context.Add(administrator);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(administrator);
    }

    // GET: ADMINISTRATORS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var administrator = await _context.Administrators.FindAsync(id);
        if (administrator == null)
        {
            return NotFound();
        }
        return View(administrator);
    }

    // POST: ADMINISTRATORS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("AdminID,Username,Email,PasswordHash")] Administrator administrator)
    {
        if (id != administrator.AdminID)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(administrator);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AdministratorExists(administrator.AdminID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(administrator);
    }

    // GET: ADMINISTRATORS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var administrator = await _context.Administrators
            .FirstOrDefaultAsync(m => m.AdminID == id);
        if (administrator == null)
        {
            return NotFound();
        }

        return View(administrator);
    }

    // POST: ADMINISTRATORS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var administrator = await _context.Administrators.FindAsync(id);
        if (administrator != null)
        {
            _context.Administrators.Remove(administrator);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool AdministratorExists(int? id)
    {
        return _context.Administrators.Any(e => e.AdminID == id);
    }
}
