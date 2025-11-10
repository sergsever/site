using Microsoft.Extensions.DependencyInjection;
using site;
using site.services;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddSingleton<IConfiguration>(builder.Configuration);
//builder.UseStartup<Startup>();
var startup = new Startup();
// Add services to the container.
//startup.ConfigureServices(builder.Services);
builder.Services.AddControllersWithViews();
builder.Services.AddScoped<PhotoService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapControllerRoute(
    name: "photo",
    pattern: "{controller=Photo}/{action=Index}/{id?}");

app.Run();
