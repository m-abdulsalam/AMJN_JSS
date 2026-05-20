using AMJN_JSS.Contracts.Serices;
using AMJN_JSS.Identity;
using AMJN_JSS.Implementation.Repositories;
using AMJN_JSS.Implementation.Services;
using AMJN_JSS.Interface.Repositories;
using AMJN_JSS.Interface.Services;
using AMJN_JSS.JSSDBContext;
using AMJN_JSS.Models.Entities;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IJamaatRepository, JamaatRepository>();
builder.Services.AddScoped<IDonationRequestRepository, DonationRequestRepository>();

// --- 2. SERVICES ---
// These handle the business logic and use the repositories above
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IMemberRequestService, MemberRequestService>();
builder.Services.AddScoped<IPresidentRequestService, PresidentRequestService>();
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<IIdentityService, IdentityService>();

// --- 3. AUTHENTICATION (Cookies) ---
// This allows the [Authorize] attributes and Roles to work
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8); // Stay logged in for a workday
    });
//app database
 
var connectionString = builder.Configuration.GetConnectionString("JSSContext");
var renderDbUrl = Environment.GetEnvironmentVariable("Database_URL");
if(!string.IsNullOrEmpty(renderDbUrl))
{
   connectionString = renderDbUrl;
}
builder.Services.AddDbContext<JSSContext>(options =>
    options.UseNpgsql(connectionString));

var app = builder.Build();


// Seed the Database
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<JSSContext>();
    var identityService = services.GetRequiredService<IIdentityService>();  
    SeedData.Seed(context, identityService);
}


// ... rest of your middleware (app.UseStaticFiles, etc.)
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();


//app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


app.Run();
