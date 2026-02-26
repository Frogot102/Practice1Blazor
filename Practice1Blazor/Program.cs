using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Practice1Blazor;
using Practice1Blazor.ApiRequest;
using Practice1Blazor.ApiRequest.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("https://localhost:7253/") });
builder.Services.AddScoped<ApiRequestService>();
builder.Services.AddSingleton<UserService>();

await builder.Build().RunAsync();
