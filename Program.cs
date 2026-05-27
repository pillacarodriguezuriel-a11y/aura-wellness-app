using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using labo6_calidad;
using AuraWellness.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// Registrar servicios personalizados
builder.Services.AddScoped<IFirebaseService, FirebaseService>();
builder.Services.AddScoped<IGeminiService, GeminiService>();

await builder.Build().RunAsync();
