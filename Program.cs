using Microsoft.EntityFrameworkCore;
using SalonBooking.Data;
using Microsoft.AspNetCore.Identity;
using SalonBooking.Areas.Identity.Data;

var builder = WebApplication.CreateBuilder(args);

//serviciile pentru paginile Razor
builder.Services.AddRazorPages();

//config baza date
builder.Services.AddDbContext<SalonContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SalonConnection") ??
    throw new InvalidOperationException("Stringul de conectare 'SalonConnection' nu a fost găsit.")));

builder.Services.AddDbContext<SalonIdentityContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("SalonConnection") ??
    throw new InvalidOperationException("Stringul de conectare 'SalonConnection' nu a fost găsit.")));

//adaug .AddRoles<IdentityRole>()
builder.Services.AddDefaultIdentity<SalonBookingUser>(options => options.SignIn.RequireConfirmedAccount = true)
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<SalonIdentityContext>();

var app = builder.Build();

//pt admin
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var userManager = services.GetRequiredService<UserManager<SalonBookingUser>>();

    //rolul adm dacă nu există
    if (!await roleManager.RoleExistsAsync("Admin"))
    {
        await roleManager.CreateAsync(new IdentityRole("Admin"));
    }

    //contul de adm de test
    string adminEmail = "admin@salon.com";
    var adminUser = await userManager.FindByEmailAsync(adminEmail);

    if (adminUser == null)
    {
        var user = new SalonBookingUser { UserName = adminEmail, Email = adminEmail, EmailConfirmed = true };
        await userManager.CreateAsync(user, "Admin123!");
        await userManager.AddToRoleAsync(user, "Admin");
    }
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapRazorPages();

app.Run();