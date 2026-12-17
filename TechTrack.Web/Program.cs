using Microsoft.EntityFrameworkCore;
using TechTrack.Api.Data;
using TechTrack.Api.Services;
using TechTrack.Web.Components;
using TechTrack.Web.Services;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddHttpClient("TechTrackApi", client =>
{
    client.BaseAddress = new Uri(
        builder.Configuration["ApiSettings:BaseUrl"]!
    );
});
builder.Services.AddScoped<CartService>();
builder.Services.AddSingleton(builder.Configuration.GetSection("Contact").Get<TechTrack.Web.Models.BusinessContact>()
    ?? new TechTrack.Web.Models.BusinessContact());
builder.Services.AddSingleton<GreetingServices>();

builder.Services.AddControllers()
    .AddApplicationPart(typeof(AppDbContext).Assembly);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();


app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
app.MapControllers();
app.Run();
