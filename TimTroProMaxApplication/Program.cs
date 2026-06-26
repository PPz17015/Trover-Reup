using BusinessObjects.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddControllersWithViews();
builder.Services.AddMemoryCache();

// Application Insights Telemetry
builder.Services.AddApplicationInsightsTelemetry();

// Add Antiforgery
builder.Services.AddAntiforgery(options =>
{
    options.HeaderName = "RequestVerificationToken";
    options.SuppressXFrameOptionsHeader = false;
});

builder.Services.AddDbContext<TimTroProMaxContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("TimTroProMaxDB")));



// Add Distributed Memory Cache for Session
builder.Services.AddDistributedMemoryCache();

// Add Session
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.Name = "TimTroProMax.Session";
});

// Add HttpContextAccessor
builder.Services.AddHttpContextAccessor();

// Add Services
builder.Services.AddScoped<TimTroProMaxApplication.Services.IPasswordService, TimTroProMaxApplication.Services.PasswordService>();
builder.Services.AddScoped<TimTroProMaxApplication.Services.IEmailService, TimTroProMaxApplication.Services.EmailService>();
builder.Services.AddScoped<TimTroProMaxApplication.Services.IVnpayService, TimTroProMaxApplication.Services.VnpayService>();
builder.Services.AddScoped<TimTroProMaxApplication.Services.ICloudinaryService, TimTroProMaxApplication.Services.CloudinaryService>();
builder.Services.AddScoped<TimTroProMaxApplication.Services.ListingSearchService>();

// Online User Tracker as Singleton
builder.Services.AddSingleton<TimTroProMaxApplication.Services.IOnlineUserTracker,
                              TimTroProMaxApplication.Services.OnlineUserTracker>();

// Configure Cloudinary
builder.Services.Configure<TimTroProMaxApplication.Services.CloudinarySettings>(
    builder.Configuration.GetSection("Cloudinary"));

//Gemini Service
builder.Services.AddHttpClient<TimTroProMaxApplication.Services.DeepseekService>();

// Add Authentication & Authorization
builder.Services.AddAuthentication("Cookies")
    .AddCookie("Cookies", options =>
    {
        options.LoginPath = "/Auth/Login";
        options.LogoutPath = "/Auth/Logout";
        options.AccessDeniedPath = "/Auth/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromDays(30); // Mặc định 30 ngày
        options.SlidingExpiration = true;
        options.Cookie.Name = "TimTroProMax.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.MaxAge = TimeSpan.FromDays(30); // Cookie tồn tại 30 ngày
    });

builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseSession();
app.UseMiddleware<TimTroProMaxApplication.Middleware.OnlineUsersMiddleware>();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Add custom auth middleware
app.UseMiddleware<TimTroProMaxApplication.Middleware.AuthMiddleware>();

app.MapRazorPages();
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Redirect root to login (only if not authenticated)
app.MapGet("/", async context =>
{
    if (!context.User.Identity?.IsAuthenticated ?? true)
    {
        context.Response.Redirect("/Auth/Login");
    }
    else
    {
        context.Response.Redirect("/Home/Home");
    }
});

app.Run();
