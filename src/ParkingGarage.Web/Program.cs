using ParkingGarage.Web.Components;
using ParkingGarage.Web.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddParkingApiClient(builder.Configuration);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

var app = builder.Build();

app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();

await app.RunAsync();
