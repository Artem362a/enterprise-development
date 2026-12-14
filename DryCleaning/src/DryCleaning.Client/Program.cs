using DryCleaning.Client;
using DryCleaning.Client.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Клиент работает в браузере и не видит переменных окружения Aspire, поэтому адрес API берётся из wwwroot/appsettings.json
var apiBaseUrl = builder.Configuration["ApiBaseUrl"]
    ?? throw new KeyNotFoundException("В конфигурации не задан адрес API: ApiBaseUrl");

builder.Services.AddScoped(_ => new HttpClient { BaseAddress = new Uri(apiBaseUrl) });
builder.Services.AddScoped<ApiClient>();

await builder.Build().RunAsync();
