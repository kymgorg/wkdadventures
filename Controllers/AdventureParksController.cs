
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wkdaventures_mirror.Data;
using wkdaventures_mirror.Models;

public class AdventureParksController : Controller
{
    private readonly WkdAdventuresContext _context;

    public AdventureParksController(WkdAdventuresContext context)
    {
        _context = context;
    }

    // GET: ADVENTUREPARKS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.AdventureParks.ToListAsync());
    }

    // GET: ADVENTUREPARKS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var adventurepark = await _context.AdventureParks
            .FirstOrDefaultAsync(m => m.ParkID == id);
        if (adventurepark == null)
        {
            return NotFound();
        }

        return View(adventurepark);
    }

    // GET: ADVENTUREPARKS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ADVENTUREPARKS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ParkID,ParkName,Location,Description")] AdventurePark adventurepark)
    {
        if (ModelState.IsValid)
        {
            _context.Add(adventurepark);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(adventurepark);
    }

    // GET: ADVENTUREPARKS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var adventurepark = await _context.AdventureParks.FindAsync(id);
        if (adventurepark == null)
        {
            return NotFound();
        }
        return View(adventurepark);
    }

    // POST: ADVENTUREPARKS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("ParkID,ParkName,Location,Description")] AdventurePark adventurepark)
    {
        if (id != adventurepark.ParkID)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(adventurepark);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AdventureParkExists(adventurepark.ParkID))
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
        return View(adventurepark);
    }

    // GET: ADVENTUREPARKS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var adventurepark = await _context.AdventureParks
            .FirstOrDefaultAsync(m => m.ParkID == id);
        if (adventurepark == null)
        {
            return NotFound();
        }

        return View(adventurepark);
    }

    // POST: ADVENTUREPARKS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var adventurepark = await _context.AdventureParks.FindAsync(id);
        if (adventurepark != null)
        {
            _context.AdventureParks.Remove(adventurepark);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool AdventureParkExists(int? id)
    {
        return _context.AdventureParks.Any(e => e.ParkID == id);
    }
}
