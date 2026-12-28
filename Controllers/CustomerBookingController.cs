using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wkdaventures_mirror.Data;
using wkdaventures_mirror.Services;

namespace wkdaventures_mirror.Controllers;

public class CustomerBookingSummariesController : Controller
{
    private readonly WkdAdventuresContext _context;
    private readonly UserContextService _userContext;

    public CustomerBookingSummariesController(
        WkdAdventuresContext context,
        UserContextService userContext)
    {
        _context = context;
        _userContext = userContext;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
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
}
