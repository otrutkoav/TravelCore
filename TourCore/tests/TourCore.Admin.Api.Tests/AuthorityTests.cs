using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Admin.Api.Infrastructure;

namespace TourCore.Admin.Api.Tests;

[TestClass]
public sealed class AuthorityTests
{
    [TestMethod]
    public async Task Development_search_only_authenticates_reads_and_strips_editor_roles()
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Development" });
        const string key = "test-key-not-used-by-any-running-server-32";
        const string audience = "TourCore.Admin.Api";
        var section = builder.Configuration.GetSection("Authentication:Jwt");
        section["Authority"] = "https://identity.example.org";
        section["Audience"] = audience;
        section["Issuer"] = "test";
        section["SigningKey"] = key;
        section["AllowDevelopmentSearch"] = "true";
        builder.Services.AddTourCoreAuthorization(builder.Configuration, builder.Environment);
        await using var app = builder.Build();
        await using var scope = app.Services.CreateAsyncScope();
        var token = new JwtSecurityToken("test", audience,
            [new Claim("aud", "TourCore.Search.Api"), new Claim("role", "CatalogReader"), new Claim("role", "CatalogAdmin")],
            expires: DateTime.UtcNow.AddMinutes(1),
            signingCredentials: new SigningCredentials(new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)), SecurityAlgorithms.HmacSha256));
        var context = new DefaultHttpContext { RequestServices = scope.ServiceProvider };
        context.Request.Headers.Authorization = "Bearer " + new JwtSecurityTokenHandler().WriteToken(token);
        context.Request.Method = HttpMethods.Get;
        var result = await context.AuthenticateAsync(JwtBearerDefaults.AuthenticationScheme);
        Assert.IsTrue(result.Succeeded);
        Assert.IsTrue(result.Principal!.IsInRole("CatalogReader"));
        Assert.IsFalse(result.Principal.IsInRole("CatalogAdmin"));

        var options = app.Services.GetRequiredService<IOptionsMonitor<JwtBearerOptions>>().Get(JwtBearerDefaults.AuthenticationScheme);
        context.Request.Method = HttpMethods.Post;
        Assert.IsNull(options.ForwardDefaultSelector!(context));
    }

    [TestMethod]
    public async Task Production_uses_authority_and_ignores_legacy_flag()
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions { EnvironmentName = "Production" });
        builder.Configuration["Authentication:Jwt:Authority"] = "https://identity.example.org/";
        builder.Configuration["Authentication:Jwt:Audience"] = "TourCore.Admin.Api";
        builder.Configuration["Authentication:Jwt:AllowDevelopmentSearch"] = "true";
        builder.Services.AddTourCoreAuthorization(builder.Configuration, builder.Environment);
        await using var app = builder.Build();
        var options = app.Services.GetRequiredService<IOptionsMonitor<JwtBearerOptions>>().Get(JwtBearerDefaults.AuthenticationScheme);

        Assert.AreEqual("https://identity.example.org", options.Authority);
        Assert.AreEqual("TourCore.Admin.Api", options.Audience);
        Assert.IsTrue(options.RequireHttpsMetadata);
        Assert.IsNull(options.ForwardDefaultSelector);
        Assert.IsNull(options.TokenValidationParameters.IssuerSigningKey);
        Assert.IsTrue(options.TokenValidationParameters.ValidTypes.SequenceEqual(["at+jwt"]));
    }

    [TestMethod]
    public async Task Insecure_authority_fails_validation_even_with_a_legacy_key()
    {
        var builder = WebApplication.CreateBuilder();
        builder.Configuration["Authentication:Jwt:Authority"] = "http://identity.example.org";
        builder.Configuration["Authentication:Jwt:Audience"] = "TourCore.Admin.Api";
        builder.Configuration["Authentication:Jwt:SigningKey"] = new string('x', 32);
        builder.Services.AddTourCoreAuthorization(builder.Configuration, builder.Environment);
        await using var app = builder.Build();
        var options = app.Services.GetRequiredService<IOptions<JwtAuthenticationOptions>>();
        Assert.ThrowsExactly<OptionsValidationException>(() => _ = options.Value);
    }
}
