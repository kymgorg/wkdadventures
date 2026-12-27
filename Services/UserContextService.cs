//MG Dec 26:  Namespace for UserContextService: Put UserContextService in a namespace
//(for example wkdaventures_mirror.Services) and add the matching using statement
//at the top of Program.cs so AddScoped<UserContextService>() resolves cleanly.
//
//

namespace wkdaventures_mirror.Services;

public class UserContextService
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public UserContextService(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public string? CurrentRole =>
        _httpContextAccessor.HttpContext?.Session.GetString("UserRole");

    public string? CurrentEmail =>
        _httpContextAccessor.HttpContext?.Session.GetString("UserEmail");

    public Int32? CurrentAdminID =>
        _httpContextAccessor.HttpContext?.Session.GetInt32("AdminID");

    public Int32? CurrentCustomerID =>
        _httpContextAccessor.HttpContext?.Session.GetInt32("CustomerID");

}
