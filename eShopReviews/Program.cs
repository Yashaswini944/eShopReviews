using ApplicationCore.Contracts.Repositories;
using ApplicationCore.Contracts.Services;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
// Dapper connection factory
builder.Services.AddSingleton<DapperConnectionFactory>(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    return new DapperConnectionFactory(config, "eShopDb");
});
// Repositories
builder.Services.AddScoped<IReviewRepository, ReviewRepository>();
// Services
builder.Services.AddScoped<IReviewService, ReviewService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "eShopDb",
    pattern: "{controller=Reviews}/{action=Index}/{id?}");
   


app.Run();
