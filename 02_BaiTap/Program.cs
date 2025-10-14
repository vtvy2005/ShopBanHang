using _02_BaiTap.Models;
using Microsoft.EntityFrameworkCore;



var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDistributedMemoryCache();  // Dùng b? nh? t?m
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // th?i gian t?n t?i
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});




builder.Services.AddDbContext<DbShopLightContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("dbShopLight")));

// Add services to the container.
builder.Services.AddControllersWithViews();

builder.Services.AddSingleton<DbHelper>();//DI cho chu?i k?t n?i ??n database

builder.Services.AddScoped<ProductModel>();//DI cho d? li?u s?n ph?m t? database

builder.Services.AddScoped<CartModel>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}



app.UseHttpsRedirection();

app.UseSession();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();


app.UseEndpoints(endpoints =>
{
    endpoints.MapControllerRoute(
        name: "areas",
        pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
    );


    endpoints.MapControllerRoute(
        name: "default",
        pattern: "{controller=Home}/{action=Index}/{id?}"
    );
});



app.Run();
