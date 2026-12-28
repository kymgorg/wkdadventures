
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wkdaventures_mirror.Models;
using wkdaventures_mirror.Data;
using wkdaventures_mirror.Services;

public class BookingsController : Controller
{
    private readonly WkdAdventuresContext _context;
    private readonly UserContextService _userContext;

    public BookingsController(WkdAdventuresContext context, UserContextService userContext)
    {
        _context = context;
        _userContext = userContext;
    }



    public async Task<IActionResult> Report()
    {
        var role = _userContext.CurrentRole;
        var query = _context.CustomerBookingSummaries.AsQueryable();

        if (role == "Admin")
        {
            // Admins see every booking across all customers
        }
        else if (role == "Customer" && _userContext.CurrentCustomerID is int customerId)
        {
            query = query.Where(b => b.CustomerID == customerId);
        }
        else
        {
            return RedirectToAction("Index", "Home");
        }

        var summaries = await query
            .OrderByDescending(b => b.BookingDate)
            .ThenByDescending(b => b.BookingID)
            .ToListAsync();

        return View(summaries);
    }

    // GET: BOOKINGS
    /* MG : replacing the table only with a view
    /* 
     * public async Task<IActionResult> Index()    
    {
        //return View(await _context.Bookings.ToListAsync());

        var bookings = await _context.Bookings
            .Include(a => a.Customer)
            .Include(a => a.Attraction)
            .ToListAsync();
            return View(bookings);
    }

    */
    // GET: BOOKINGS
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var rows = await _context.CustomerBookingSummaries
            .OrderBy(r => r.BookingID)
            .ThenBy(r => r.CustomerID)
            .ToListAsync();

        return View(rows);
    }


    // GET: BOOKINGS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var booking = await _context.Bookings
            .Include(a => a.Customer)
            .Include(a => a.Attraction)
            .FirstOrDefaultAsync(m => m.BookingID == id);
        if (booking == null)
        {
            return NotFound();
        }

        return View(booking);
    }

    // GET: BOOKINGS/Create
    [HttpGet]
    public IActionResult Create()
    {
        if (_userContext.CurrentCustomerID is null) 
        {
            return RedirectToAction("Index", "Home");
        }
        var booking = new Booking
        {
            CustomerID = _userContext.CurrentCustomerID.Value,
            BookingDate = DateTime.Now
            // MG Dec 26: The model for BookingDate does not have a default Now() value so when it's rendered on the view it was defaulting to 01/01/0000
            // - this forces it to current date-time. 

        };

        return View(booking);

    }

    // POST: BOOKINGS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("AttractionId,ParkID,Status,BookingDate,CreatedAt,TotalPrice")] Booking booking)
    {

        if (_userContext.CurrentCustomerID is null)
        {
            return RedirectToAction("Index", "Home");
        }

        // Re-apply from Session on the server so posted form values can't be tampered with
        booking.CustomerID = _userContext.CurrentCustomerID.Value;

        //MG Edits here
        // Remove navigation properties (and CustomerID if validated before assignment)
        ModelState.Remove(nameof(Booking.CustomerID));
        ModelState.Remove(nameof(Booking.Customer));
        ModelState.Remove(nameof(Booking.Attraction));


        if (ModelState.IsValid)
        {
            _context.Add(booking);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }
        foreach (var entry in ModelState.Where(e => e.Value?.Errors.Count > 0))
        {
            foreach (var error in entry.Value!.Errors)
            {
                Console.WriteLine($"Invalid field '{entry.Key}': {error.ErrorMessage}");
            }
        }
        return View(booking);
    }

    // GET: BOOKINGS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (_userContext.CurrentRole != "Admin")
        {
            return RedirectToAction("Index", "Home");
        }

        if (id == null)
        {
            return NotFound();
        }

        var booking = await _context.Bookings.FindAsync(id);
        if (booking == null)
        {
            return NotFound();
        }
        return View(booking);
    }

    // POST: BOOKINGS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    //
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? bookingid, [Bind("BookingID,CustomerID,AttractionId,ParkID,Status,BookingDate,CreatedAt,TotalPrice")] Booking booking)
    {

        if (_userContext.CurrentRole != "Admin")
        {
            return RedirectToAction("Index", "Home");
        }

        if (bookingid != booking.BookingID)
        {
            return NotFound();
        }

        ModelState.Remove(nameof(Booking.CustomerID));
        ModelState.Remove(nameof(Booking.Customer));
        ModelState.Remove(nameof(Booking.Attraction));

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(booking);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookingExists(booking.BookingID))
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
        return View(booking);
    }

    // GET: BOOKINGS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {

        if (_userContext.CurrentRole != "Admin")
        {
            return RedirectToAction("Index", "Home");
        }

        if (id == null)
        {
            return NotFound();
        }

        var booking = await _context.Bookings
            .FirstOrDefaultAsync(m => m.BookingID == id);
        if (booking == null)
        {
            return NotFound();
        }

        return View(booking);
    }

    // POST: BOOKINGS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {

        if (_userContext.CurrentRole != "Admin")
        {
            return RedirectToAction("Index", "Home");
        }

        var booking = await _context.Bookings.FindAsync(id);
        if (booking != null)
        {
            _context.Bookings.Remove(booking);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool BookingExists(int? bookingid)
    {
        return _context.Bookings.Any(e => e.BookingID == bookingid);
    }
}
