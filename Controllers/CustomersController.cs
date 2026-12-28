
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wkdaventures_mirror.Models;
using wkdaventures_mirror.Data;
using wkdaventures_mirror.Services;

public class CustomersController : Controller
{
    private readonly WkdAdventuresContext _context;
    private readonly UserContextService _userContext;

    public CustomersController(
      WkdAdventuresContext context,
      UserContextService userContext)
    {
        _context = context;
        _userContext = userContext;
    }


    // GET: CUSTOMERS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Customers.ToListAsync());
    }

    // GET: CUSTOMERS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var customer = await _context.Customers
            .FirstOrDefaultAsync(m => m.CustomerID == id);
        if (id == null)
        {
            return NotFound();
        }

        return View(customer);
    }

    // GET: CUSTOMERS/Create
    [HttpGet]
    public IActionResult Create(string? email = null)
    {
        var model = new Customer
        {
            Email = email ?? TempData["PrefillEmail"]?.ToString() ?? string.Empty
        };
        return View(model);
    }

    // POST: CUSTOMERS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CustomerID,FirstName,LastName,Email,Phone")] Customer customer)
    {
        if (ModelState.IsValid)
        {
            customer.Email = customer.Email.Trim().ToLowerInvariant();
            _context.Add(customer);
            await _context.SaveChangesAsync();

            HttpContext.Session.SetString("UserRole", "Customer");
            HttpContext.Session.SetString("UserEmail", customer.Email);

            return RedirectToAction(nameof(Index));
        }
        return View(customer);
    }

    // GET: CUSTOMERS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var customer = await _context.Customers.FindAsync(id);
        if (customer == null)
        {
            return NotFound();
        }
        return View(customer);
    }

    // POST: CUSTOMERS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? customerid, [Bind("CustomerID,FirstName,LastName,Email,Phone,CreatedAt")] Customer customer)
    {
        if (customerid != customer.CustomerID)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(customer);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CustomerExists(customer.CustomerID))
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
        return View(customer);
    }

    // GET: CUSTOMERS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var customer = await _context.Customers
            .FirstOrDefaultAsync(m => m.CustomerID == id);
        if (customer == null)
        {
            return NotFound();
        }

        return View(customer);
    }

    // POST: CUSTOMERS/Delete/5
    /*
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var customer = await _context.Customers.FindAsync(id);
        if (customer != null)
        {
            _context.Customers.Remove(customer);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    */
    // POST: CUSTOMERS/Delete/5

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        if (_userContext.CurrentRole != "Admin")
        {
            return RedirectToAction("Index", "Home");
        }

        var hasDependencies =
            await _context.Bookings.AnyAsync(b => b.CustomerID == id);
        if (hasDependencies)
        {
            TempData["DeleteError"] = "Cannot delete this customer because bookings are still linked to it.";
            return RedirectToAction(nameof(Delete), new { id });
        }

        var customer = await _context.Customers.FindAsync(id);
        if (customer != null)
        {
            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private bool CustomerExists(int? id)
    {
        return _context.Customers.Any(e => e.CustomerID == id);
    }
}
