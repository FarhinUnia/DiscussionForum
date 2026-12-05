
using DiscussionForum.Services;
using DiscussionForum.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddControllersWithViews();

builder.Services.AddHttpContextAccessor();

// Identity API
builder.Services.AddHttpClient("IdentityApi", client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["Identity:BaseUrl"]
        ?? "http://host.docker.internal:3000/01-identity-users/");
});

// Module 2 Course API
builder.Services.AddHttpClient<CourseService>(client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["CourseApi:BaseUrl"]
        ?? "http://host.docker.internal:3000/");
});

builder.Services.AddScoped<IdentityService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (!app.Environment.IsEnvironment("Testing"))
{
    // Wait for SQL Server and apply database migrations.
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider
            .GetRequiredService<ApplicationDbContext>();

        var retries = 10;

        for (int attempt = 1; attempt <= retries; attempt++)
        {
            try
            {
                await db.Database.MigrateAsync();
                Console.WriteLine("Database migrations applied successfully.");
                break;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Database migration attempt {attempt} failed:");
                Console.WriteLine(ex.Message);

                if (attempt == retries)
                {
                    throw;
                }

                await Task.Delay(3000);
            }
        }
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseRouting();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();

public partial class Program { }
