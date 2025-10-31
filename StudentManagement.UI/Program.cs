using StudentManagement.Repository;
using StudentManagement.UI.Services;

var builder = WebApplication.CreateBuilder(args);

// ---------------------------
// Add Services to the Container
// ---------------------------
builder.Services.AddControllersWithViews();

// Register HTTP Clients
builder.Services.AddHttpClient<IStudentService, StudentService>();
builder.Services.AddHttpClient<IAuthService, AuthService>();
builder.Services.AddHttpContextAccessor();
// Register Repositories (optional if used directly)
builder.Services.AddScoped<IAuthService, AuthService>();

// Session configuration
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);  // Session expiry
    options.Cookie.HttpOnly = true;                  // Prevent JS access
    options.Cookie.IsEssential = true;               // GDPR compliance
    options.Cookie.SameSite = SameSiteMode.Strict;   // CSRF protection
});

// ---------------------------
// Build App
// ---------------------------
var app = builder.Build();

// ---------------------------
// Configure HTTP Request Pipeline
// ---------------------------
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
builder.Services.AddHttpContextAccessor();

// ? Session must come BEFORE UseRouting & UseAuthorization
app.UseSession();

app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Login}/{action=Login}/{id?}");

app.Run();
