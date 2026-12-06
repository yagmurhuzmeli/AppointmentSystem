
using Microsoft.EntityFrameworkCore;
using AppointmentSystem.Application.Interfaces;
using AppointmentSystem.Persistence.Data;
using AppointmentSystem.Persistence.Repositories;
using AppointmentSystem.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Veritabaný baðlantýsý
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Generic Repository kaydý
builder.Services.AddScoped(
    typeof(IGenericRepository<>),
    typeof(GenericRepository<>));

// Dosya yükleme servisi kaydý
builder.Services.AddScoped<IFileService, FileService>();

// MVC servisleri
builder.Services.AddControllersWithViews();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
