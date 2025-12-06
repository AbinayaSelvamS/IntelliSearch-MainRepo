
using IntelliSearch.Api.Extensions;
using Ocelot.Cache.CacheManager;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;



var builder = WebApplication.CreateBuilder(args);
// Configure Serilog
builder.Host.ConfigureSerilogLogging();

builder.Configuration.AddJsonFile("ocelot.json", false, true);
builder.Services
    .AddOcelot(builder.Configuration)
    .AddCacheManager(x=>x.WithDictionaryHandle());
var app = builder.Build();
await app.UseOcelot();
app.Run();
