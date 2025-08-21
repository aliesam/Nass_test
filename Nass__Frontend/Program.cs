using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Nass__Frontend.Data;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<Nass__FrontendContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Nass__FrontendContext") ?? throw new InvalidOperationException("Connection string 'Nass__FrontendContext' not found.")));
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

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
app.UseSession();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
