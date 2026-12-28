using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using wkdaventures_mirror.Data;
using wkdaventures_mirror.Models;

namespace wkdaventures_mirror.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly WkdAdventuresContext _context;

        public HomeController(ILogger<HomeController> logger, WkdAdventuresContext context)
        {
            _logger = logger;
            _context = context;
        }

        // MG Dec 26 : Adding email lookup
        [HttpGet]

        // MG ViewBag (push from controller): Works fine for a single page like Home/Index.cshtml,
        // because only that one action needed to populate it. The catch is that ViewBag lasts for only that single request
        public IActionResult Index()
        {
            ViewBag.UserRole = HttpContext.Session.GetString("UserRole");
            ViewBag.UserEmail = HttpContext.Session.GetString("UserEmail");
            return View();
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> LookupEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                TempData["LookupError"] = "Please enter a valid email address.";
                return RedirectToAction(nameof(Index));
            }

            var normalizedEmail = email.Trim().ToLowerInvariant();

            // Check Administrators first so Admin always takes precedence

            var admin = await _context.Administrators
                .Where(a => a.Email.ToLower() == normalizedEmail)
                .Select(a => new { a.AdminID, a.Email })
                .FirstOrDefaultAsync();

            var customer = await _context.Customers
                .Where(c => c.Email.ToLower() == normalizedEmail)
                .Select(c => new { c.CustomerID, c.Email })
                .FirstOrDefaultAsync();

            
            if ((admin !=null))
            {
                HttpContext.Session.SetString("UserEmail", normalizedEmail);
                if (customer !=null)
                {
                    HttpContext.Session.SetString("UserRole", "Admin");
                    HttpContext.Session.SetInt32("AdminID", admin.AdminID);
                    HttpContext.Session.SetInt32("CustomerID", customer.CustomerID);

                }
                else
                {
                    HttpContext.Session.SetString("UserRole", "Admin");
                    HttpContext.Session.SetInt32("AdminID", admin.AdminID);
                    HttpContext.Session.SetInt32("CustomerID", 0);

                }
                return RedirectToAction(nameof(Index));
            }
            else if ((customer != null) && (admin ==null))
            {
                HttpContext.Session.SetString("UserEmail", normalizedEmail);
                HttpContext.Session.SetString("UserRole", "Customer");
                HttpContext.Session.SetInt32("CustomerID", customer.CustomerID);
                return RedirectToAction(nameof(Index));
            }

            /* if (admin != null)
            {
                HttpContext.Session.SetString("UserRole", "Admin");
                HttpContext.Session.SetString("UserEmail", normalizedEmail);
                HttpContext.Session.SetInt32("UserID", admin.AdminID);
                return RedirectToAction(nameof(Index));
            }
            else if (customer != null)
            {
                HttpContext.Session.SetString("UserRole", "Customer");
                HttpContext.Session.SetString("UserEmail", normalizedEmail);
                HttpContext.Session.SetInt32("UserID", customer.CustomerID);
                return RedirectToAction(nameof(Index));
            }
            */
            else
            {
                // Not found in either table: pass email to /Customers/Create
                TempData["PrefillEmail"] = email.Trim();
                return RedirectToAction("Create", "Customers");
            }
 
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
