using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Events;
using wkdadventures_mirror.Data;
using wkdaventures_mirror.Data;
using wkdaventures_mirror.Services;
//new start
var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("wkdaventures_mirrorContext") ?? throw new InvalidOperationException("Connection string 'wkdaventures_mirrorContext' not found.");

//MG DDev 26 Adding logging
// this is using Serilog. You are restricted to fixed severity levels. "AUDIT" is found in the SourceContext 

Serilog.Debugging.SelfLog.Enable(msg => Console.Error.WriteLine($"[Serilog SelfLog] {msg}"));

builder.Host.UseSerilog((context, services, loggerConfiguration) =>
    loggerConfiguration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services));

//For SQL command logging  

builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<SaveSqlAuditInterceptor>();

builder.Services.AddDbContext<WkdAdventuresContext>((serviceProvider, options) =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("wkdaventures_mirrorContext"));

    options.AddInterceptors(
        serviceProvider.GetRequiredService<SaveSqlAuditInterceptor>());
});



// MG Debug :  Duplicate - remove this. 
// builder.Services.AddDbContext<WkdAdventuresContext>(options => options.UseSqlServer(connectionString));

// Add services to the container.
//MG 26 Dec : Enable session services and add the middleware before MapControllerRoute.
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddScoped<UserContextService>();




var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}


app.UseSerilogRequestLogging(options =>
{
    options.GetLevel = (httpContext, elapsed, ex) =>
        ex != null || httpContext.Response.StatusCode >= StatusCodes.Status400BadRequest
            ? LogEventLevel.Warning
            : LogEventLevel.Debug;
});

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
