using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using LaHueseraFront;
using LaHueseraFront.Servicios;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var urlLocal = "https://lahuesera-api-itm-atgudrdvdsbhgzct.brazilsouth-01.azurewebsites.net";
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(urlLocal) });
builder.Services.AddScoped<IRepositorio, Repositorio>();
builder.Services.AddScoped<SesionServicio>();

await builder.Build().RunAsync();
