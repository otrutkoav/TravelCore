
using System.Reflection;
using Microsoft.EntityFrameworkCore;
using TourCore.Admin.Api.Infrastructure;
using TourCore.Infrastructure.Postgres;
using TourCore.Infrastructure.Postgres.Persistence;
using TourCore.ServiceDefaults;
using TourCore.Api.Errors;

namespace TourCore.Admin.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.AddTourCoreObservability();

            builder.Services.AddControllers().AddJsonOptions(options =>
                options.JsonSerializerOptions.PropertyNamingPolicy = null);
            // WriteAsJsonAsync in status and exception middleware uses the HTTP serializer.
            builder.Services.ConfigureHttpJsonOptions(options =>
                options.SerializerOptions.PropertyNamingPolicy = null);
            builder.Services.AddTravelCoreModelValidation((context, errors) =>
                new ApiErrorResponse
                {
                    Code = "validation_error",
                    Message = "Ошибка валидации.",
                    Details = errors.ToDictionary(
                        pair => pair.Key,
                        pair => pair.Value.Select(message => new ValidationErrorItem
                        {
                            Code = "model_binding_error",
                            Message = message
                        }).ToArray()),
                    TraceId = context.GetTraceId()
                });
            builder.Services.AddTourCoreAuthorization(builder.Configuration, builder.Environment);
            builder.Services.AddCatalogAndProductApplication();
            builder.Services.AddPostgresInfrastructure(builder.Configuration);
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new()
                {
                    Title = "TourCore Admin API",
                    Version = "v1"
                });
                options.CustomSchemaIds(type => type.FullName?.Replace('+', '.') ?? type.Name);
                options.AddTourCoreJwtSecurity(builder.Configuration);
                var xmlComments = new[]
                {
                    $"{Assembly.GetExecutingAssembly().GetName().Name}.xml",
                    "TourCore.Catalog.Application.xml",
                    "TourCore.Catalog.Contracts.xml",
                    "TourCore.Product.Application.xml",
                    "TourCore.Product.Contracts.xml"
                };
                foreach (var xmlFile in xmlComments)
                {
                    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                    if (File.Exists(xmlPath))
                        options.IncludeXmlComments(xmlPath);
                }
            });

            var app = builder.Build();

            if (args.Any(argument =>
                    string.Equals(argument, "--migrate-only", StringComparison.OrdinalIgnoreCase)))
            {
                using var scope = app.Services.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<TourCoreDbContext>();
                dbContext.Database.Migrate();
                return;
            }

            app.UseTravelCoreRequestLogging();
            app.UseMiddleware<ApiExceptionMiddleware>();
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(options =>
                {
                    options.OAuthClientId("admin-swagger");
                    options.OAuthUsePkce();
                    options.OAuthScopes("tourcore.admin");
                });
            }

            app.UseHttpsRedirection();

            app.UseTourCoreApiStatusCodes();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapTourCoreHealthChecks();
            app.MapControllers();

            app.Run();
        }
    }
}
