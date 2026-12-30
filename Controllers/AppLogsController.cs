
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using wkdaventures_mirror.Data;

public class AppLogsController : Controller
{
    private readonly WkdAdventuresContext _context;

    public AppLogsController(WkdAdventuresContext context)
    {
        _context = context;
    }

    // GET: APPLOGS
    public async Task<IActionResult> Index()
    {
        var auditLogs = await _context.AppLogs
            .AsNoTracking()
            .Where(log => log.SourceContext == "Audit")
            .OrderByDescending(log => log.TimeStamp)
            .Take(200)
            .ToListAsync();

        return View(auditLogs);
    }


    private bool AppLogExists(int? id)
    {
        return _context.AppLogs.Any(e => e.Id == id);
    }
}
