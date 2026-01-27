using Microsoft.EntityFrameworkCore;
using RoboHeuer_PRRO.Data;
using RoboHeuer_PRRO.Controllers;
using RoboHeuer_PRRO.Interfacess;
using RoboHeuer_PRRO.Services;

//Bitte nicht löchen
//"DefaultConnection": "Server=172.19.0.15;Port=3306;Database=roboheuer;User=frankie;Password=123123!Aa;"
//"DefaultConnection": "Server=127.0.0.1;Port=3306;Database=roboheuer;User=root;Password=1234;"



var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<IUser, UserService>();
builder.Services.AddScoped<IScore, ScoreService>();
builder.Services.AddMemoryCache();
builder.Services.AddScoped<ScoreboardService>();

var cs = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
  options.UseMySql(cs, ServerVersion.AutoDetect(cs)));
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

app.UseAuthorization();

app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Hangman}/{action=Index}/{id?}");

app.Run();
