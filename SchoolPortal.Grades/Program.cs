// ═══════════════════════════════════════════════════════════════
// Grades Microservice — Application Entry Point
// ═══════════════════════════════════════════════════════════════
// Configures ASP.NET Core MVC, EF Core with SQL Server (Grade
// database), and a typed HttpClient (StudentService) to communicate
// with the Students microservice over HTTP. Auto-migrates on startup.
// ═══════════════════════════════════════════════════════════════

using Microsoft.EntityFrameworkCore;
using SchoolPortal.Grades.Data;
using SchoolPortal.Grades.Services;
using System.Net.Http.Headers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<GradesDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

// Register typed HttpClient for inter-service communication
builder.Services.AddHttpClient<IStudentService, StudentService>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration.GetValue<string>("StudentsApi:BaseUrl") 
        ?? "http://localhost:5098");
    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
});
var app = builder.Build();

// Auto-migrate the Grade database schema
//using (var scope = app.Services.CreateScope())
//{
//    var context = scope.ServiceProvider.GetRequiredService<GradesDbContext>();
//    await context.Database.EnsureCreatedAsync();
//    await context.Database.MigrateAsync();
//}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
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