using CarWash.Wasm;
using CarWash.Wasm.Api;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var apiUrl = builder.Configuration["services:carwash-api:http:0"]
    ?? builder.Configuration["ApiUrl"]
    ?? throw new InvalidOperationException("Не задан адрес API автомойки.");

builder.Services.AddScoped(_ => new HttpClient { BaseAddress = new Uri(apiUrl) });
builder.Services.AddScoped<CarWashClient>();
builder.Services.AddMudServices();

await builder.Build().RunAsync();
