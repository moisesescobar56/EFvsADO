using Microsoft.EntityFrameworkCore;
using Performance.BL;
using Performance.DAL;

var builder = WebApplication.CreateBuilder(args);

// MVC
builder.Services.AddControllersWithViews();

// DbContext
//builder.Services.AddDbContext<AppDbContext>(options =>
//    options.UseMySql(
//        builder.Configuration.GetConnectionString("MySql"),
//        ServerVersion.AutoDetect(
//            builder.Configuration.GetConnectionString("MySql")
//        )
//    )
//);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("MySql"),
        new MySqlServerVersion(new Version(8, 0, 32))
    )
);


// ADO Repository (pasamos connection string)
builder.Services.AddScoped(sp =>
    new ProductoDAL(
        builder.Configuration.GetConnectionString("MySql")
    )
);

// EF Repository
builder.Services.AddScoped<ProductoEF>();

// Business Service
builder.Services.AddScoped<StressService>();

var app = builder.Build();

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
    pattern: "{controller=Stress}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
