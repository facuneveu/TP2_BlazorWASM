using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.AspNetCore.Components.Web;   // ← agregar esta línea

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<TP2_BlazorWASM.Components.App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

await builder.Build().RunAsync();