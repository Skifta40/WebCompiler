using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Threading.RateLimiting;
using Webcompiler.Data;
using Webcompiler.Models;
using Webcompiler.Repositories;
using Webcompiler.Services;

AppContext.SetSwitch("Npgsql.EnableStoredProcedureCompatMode", true);
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddSession();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Home/Index";
        options.AccessDeniedPath = "/Home/Index";
        options.Cookie.HttpOnly = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.SlidingExpiration = true;

        options.Events.OnRedirectToLogin = ctx =>
        {
            if (ctx.Request.Path.StartsWithSegments("/Home/RunCode"))
                ctx.Response.StatusCode = StatusCodes.Status401Unauthorized;
            else if (ctx.Request.Path.StartsWithSegments("/Professor"))
                ctx.Response.Redirect("/Professor/Login");
            else
                ctx.Response.Redirect("/Home/Index");
            return Task.CompletedTask;
        };
    });
builder.Services.AddScoped<IProfessorsRepository, ProfessorsRepository>();
builder.Services.AddScoped<ICodeExecutionService, CodeExecutionService>();
builder.Services.AddScoped<IAssessmentsRepository, AssessmentsRepository>();
builder.Services.AddHostedService<ContainerJanitor>();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("auth", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1)
            }));
});


var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<ICodeRepository, CodeRepository>();
builder.Services.AddScoped<IContainersRepository, ContainersRepository>();
builder.Services.AddScoped<IStudentsRepository, StudentsRepository>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        dbContext.Database.Migrate();
        if (!dbContext.Professors.Any())
        {
            var seedPassword = builder.Configuration["SeedProfessor:Password"]
                ?? throw new InvalidOperationException("Set SeedProfessor:Password (use user-secrets).");
            dbContext.Professors.Add(new Professor
            {
                Name = "admin",
                Password = BCrypt.Net.BCrypt.HashPassword(seedPassword)
            });
            dbContext.SaveChanges();
        }

        if (dbContext.Database.CanConnect())
        {
            Console.WriteLine("Database Connection Successful!");
        }
        else
        {
            Console.WriteLine("Database Connection Failed.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();