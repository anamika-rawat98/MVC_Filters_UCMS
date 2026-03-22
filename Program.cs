using Assignment_3.Data;
using Assignment_3.Filters;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// MVC + Filters:
// - FooterFilter: adds the footer message to every Razor view.
// - GlobalExceptionFilter: catches unhandled controller errors and shows a friendly error page.
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add<FooterFilter>();
    options.Filters.Add<GlobalExceptionFilter>();
});

// ActivityLogFilter is applied only on CourseController (controller-level attribute).
builder.Services.AddScoped<ActivityLogFilter>();

// SQLite (EF Core) database for Courses/Students/Registrations.
builder.Services.AddDbContext<UcmsDbContext>(options =>
{
    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=ucms_migrations.db";
    options.UseSqlite(connectionString);
});

var app = builder.Build();

// Apply migrations, then add a tiny bit of starter data.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<UcmsDbContext>();
    db.Database.Migrate();
    UcmsSeed.EnsureSeeded(db);
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
