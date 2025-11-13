using Microsoft.AspNetCore.Session;
using MongoDB.Driver;
using NHPCComplaintSystem.Models;
using NHPCComplaintSystem.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IFeedbackService, FeedbackService>();
builder.Services.AddScoped<IComplaintService, ComplaintService>();
builder.Services.AddScoped<IUserService, UserService>();


builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// Mongo settings
var mongoConn = builder.Configuration.GetConnectionString("MongoDB") ?? "mongodb://localhost:27017";
var client = new MongoClient(mongoConn);
var database = client.GetDatabase(builder.Configuration["MongoDB:Database"] ?? "NHPCComplaints");
builder.Services.AddSingleton<IMongoDatabase>(database);

// DI
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IComplaintService, ComplaintService>();
builder.Services.AddScoped<ITechnicianService, TechnicianService>();
builder.Services.AddScoped<IAdminRequestService, AdminRequestService>();
builder.Services.AddScoped<IFeedbackService, FeedbackService>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseSession();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

// Seed SuperAdmin
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<IMongoDatabase>();
    var users = db.GetCollection<User>("Users");

    var existingSuperAdmin = await users.Find(u => u.Role == UserRole.SuperAdmin).FirstOrDefaultAsync();
    if (existingSuperAdmin == null)
    {
        var superAdmin = new User
        {
            Username = "superadmin",
            Email = "superadmin@nhpc.com",
            Role = UserRole.SuperAdmin,
            IsApproved = true,
            Password = BCrypt.Net.BCrypt.HashPassword("SuperPass123") // ✅ hash before saving
        };

        await users.InsertOneAsync(superAdmin);
        Console.WriteLine("✅ SuperAdmin seeded: Username=superadmin, Password=SuperPass123");
    }
};

// ✅ Seed default Technicians for all departments
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<IMongoDatabase>();
    var technicians = db.GetCollection<Technician>("Technicians");

    var existingTechs = await technicians.Find(_ => true).ToListAsync();
    if (existingTechs.Count == 0)
    {
        var defaultTechs = new List<Technician>
        {
            new Technician { Name = "Ravi Kumar", Department = "Electrical", IsAvailable = true },
            new Technician { Name = "Amit Verma", Department = "Civil", IsAvailable = true },
            new Technician { Name = "Neha Sharma", Department = "HR", IsAvailable = true },
            new Technician { Name = "Rajesh Gupta", Department = "Finance", IsAvailable = true }
        };
        await technicians.InsertManyAsync(defaultTechs);
        Console.WriteLine("✅ Default technicians seeded successfully");
    }
}


app.Run();
