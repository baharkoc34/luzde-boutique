using LuzdeButik.Services;
using LuzdeButik.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.SiparisYonetiminiEkle();
builder.MagazaUyeliginiEkle();

builder.Services.AddDbContext<LuzdeDbContext>(options =>
    options.UseSqlite("Data Source=luzde.db"));

var app = builder.Build();
await app.MagazaUyeliginiHazirlaAsync();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseRateLimiter();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
