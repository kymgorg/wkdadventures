
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using wkdaventures_mirror.Data;
using wkdaventures_mirror.Models;
using wkdaventures_mirror.Services;

public class AttractionsController : Controller
{
    private readonly WkdAdventuresContext _context;
    private readonly UserContextService _userContext;

    //MG 26 - adding logging
    private readonly ILogger<AttractionsController> _logger;



    //Create special AUDIT category
    private readonly ILogger _auditLogger;

    public AttractionsController(
      WkdAdventuresContext context,
      UserContextService userContext,
      ILogger<AttractionsController> logger,
       ILoggerFactory loggerFactory)
    {
        _context = context;
        _logger = logger;
        _userContext = userContext;
        _auditLogger = loggerFactory.CreateLogger("Audit");
    }


    private void PopulateParksDropDown(object? selectedPark = null)
    {
        ViewData["ParkID"] = new SelectList(
            _context.AdventureParks.OrderBy(p => p.ParkName),
            "ParkID",
            "ParkName",
            selectedPark);
    }

    // GET: Attractions/Report
    [HttpGet]
    public async Task<IActionResult> Report()
    {
        var rows = await _context.AttractionParkSummaries
            .OrderBy(r => r.ParkName)
            .ThenBy(r => r.AttractionName)
            .ToListAsync();

        return View(rows);
    }


    // GET: ATTRACTIONS
    public async Task<IActionResult> Index()    
    {
        var attractions = await _context.Attractions
            .Include(a => a.Park)
            .OrderBy(a => a.AttractionName)
            .ToListAsync();

        return View(attractions);
    }

    // GET: ATTRACTIONS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var attraction = await _context.Attractions
            .Include(a => a.Park)
            .FirstOrDefaultAsync(m => m.AttractionID == id);



        if (attraction == null)
        {
            return NotFound();
        }

        return View(attraction);
    }

    // GET: ATTRACTIONS/Create
    public IActionResult Create()
    {
        PopulateParksDropDown();
        return View();
    }

    // POST: ATTRACTIONS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("AttractionID,ParkID,AttractionName,Description,Price")] Attraction attraction)
    {
        if (ModelState.IsValid)
        {
            _context.Add(attraction);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        else
        {
           string errorMessage = "Please correct the following errors:\n";
            foreach (var modelState in ModelState.Values)
            {
                foreach (var error in modelState.Errors)
                {
                    errorMessage += $"- {error.ErrorMessage}\n";
                }
            }
            ModelState.AddModelError(string.Empty, errorMessage);
        }
        PopulateParksDropDown(attraction.ParkID);
        return View(attraction);
    }

    // GET: ATTRACTIONS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var attraction = await _context.Attractions.FindAsync(id);
        if (attraction == null)
        {
            return NotFound();
        }

        PopulateParksDropDown(attraction.ParkID);
        return View(attraction);
    }

    // POST: ATTRACTIONS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("AttractionID,ParkID,AttractionName,Description,Price")] Attraction attraction)
    {
        

       var adminEmail = _userContext.CurrentEmail ?? "unknown";
        

        if (id != attraction.AttractionID)
        {
            _logger.LogWarning(
            "Edit failed: route ID {RouteId} did not match AttractionID {AttractionId}.",
            id,
            attraction.AttractionID);
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(attraction);
                await _context.SaveChangesAsync();

                _auditLogger.LogInformation(
                "Updated Attraction {AttractionId} ({AttractionName}) in park {ParkId} by {admin_email} .",
                attraction.AttractionID,
                attraction.AttractionName,
                attraction.ParkID,
                adminEmail);

            }
            catch (DbUpdateConcurrencyException ex)
            {
                if (!_context.Attractions.Any(e => e.AttractionID == attraction.AttractionID))
                {
                    _logger.LogWarning(
                        ex,
                        "Concurrency error: attraction {AttractionId} no longer exists.",
                        attraction.AttractionID);
                    return NotFound();
                }
                else
                {
                    _logger.LogError(
                    ex,
                    "Concurrency conflict while updating attraction {AttractionId}.",
                    attraction.AttractionID);
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        _logger.LogWarning(
            "Edit validation failed for attraction {AttractionId}. ModelState errors: {ErrorCount}.",
            attraction.AttractionID,
            ModelState.ErrorCount);
        PopulateParksDropDown(attraction.ParkID);
        return View(attraction);
    }

    // GET: ATTRACTIONS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var attraction = await _context.Attractions
            .Include(a => a.Park)
            .FirstOrDefaultAsync(m => m.AttractionID == id);
        if (attraction == null)
        {
            return NotFound();
        }

        return View(attraction);
    }

    // POST: ATTRACTIONS/Delete/5
    /* 
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var attraction = await _context.Attractions.FindAsync(id);
        if (attraction != null)
        {
            _context.Attractions.Remove(attraction);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    */

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        if (_userContext.CurrentRole != "Admin")
        {
            return RedirectToAction("Index", "Home");
        }

        var hasDependencies =
            await _context.Bookings.AnyAsync(b => b.AttractionId == id);
        if (hasDependencies)
        {
            TempData["DeleteError"] = "Cannot delete this attraction because bookings are still linked to it.";
            return RedirectToAction(nameof(Delete), new { id });
        }

        var attraction = await _context.Attractions.FindAsync(id);
        if (attraction != null)
        {
            _context.Attractions.Remove(attraction);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }



    private bool AttractionExists(int? attractionid)
    {
        return _context.Attractions.Any(e => e.AttractionID == attractionid);
    }
}
