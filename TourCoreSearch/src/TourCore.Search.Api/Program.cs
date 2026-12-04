using System.Reflection;
using Microsoft.OpenApi.Models;
using TourCore.Search.Api;
using TourCore.Search.Application;
using TourCore.Search.Infrastructure.Http;

var builder = WebApplication.CreateBuilder(args);
builder.AddSearchObservability();
builder.Services.AddControllers().AddJsonOptions(options => options.JsonSerializerOptions.PropertyNamingPolicy = null);
builder.Services.AddScoped<TourSearchService>();
builder.Services.AddSearchHttpInfrastructure(builder.Configuration, builder.Environment);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "TourCore Search API", Version = "v1" });
    options.CustomSchemaIds(type => type.FullName?.Replace('+', '.') ?? type.Name);
    foreach (var name in new[] { Assembly.GetExecutingAssembly().GetName().Name, "TourCore.Search.Contracts", "TourCore.Search.Application" })
    {
        var path = Path.Combine(AppContext.BaseDirectory, $"{name}.xml");
        if (File.Exists(path)) options.IncludeXmlComments(path);
    }
});

var app = builder.Build();
app.UseMiddleware<SearchExceptionMiddleware>();
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }
app.UseHttpsRedirection();
app.MapSearchHealthChecks();
app.MapControllers();
app.Run();

public partial class Program;
