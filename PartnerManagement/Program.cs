using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using PartnerManagement;
using PartnerManagement.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Load configuration from wwwroot/appsettings.json
var httpClient = new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) };
builder.Services.AddScoped(sp => httpClient);

// Register services
builder.Services.AddScoped(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    string apiBaseUrl = config.GetConnectionString("API") ?? throw new MissingFieldException("API url missing in appsettings!");
    return new PartnerHttpClient(httpClient, sp.GetRequiredService<ILogger<PartnerHttpClient>>(), apiBaseUrl);
});
builder.Services.AddScoped<PartnerService>();
builder.Services.AddScoped(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    string apiBaseUrl = config.GetConnectionString("API") ?? throw new MissingFieldException("API url missing in appsettings!");
    return new PolicyService(httpClient, sp.GetRequiredService<ILogger<PolicyService>>(), apiBaseUrl);
});
builder.Services.AddScoped<ValidatorService>();

await builder.Build().RunAsync();
