using System.Net;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Admin.Api.Infrastructure;
using TourCore.Application.Abstractions;
using TourCore.Application.Common.Queries;
using TourCore.Application.Services.HotelExtras.Queries;
using TourCore.Application.Services.ServiceOptions.Commands;
using TourCore.Contracts.Common;
using TourCore.Contracts.Services.HotelExtras;
using TourCore.Contracts.Services.ServiceOptions;

namespace TourCore.Admin.Api.Tests;

[TestClass]
public sealed class ServiceCatalogHttpTests
{
    private const string Root = "/api/v1/services/";

    [TestMethod]
    public async Task Admin_policies_binding_and_validation_use_the_real_http_pipeline()
    {
        await using var factory = new CatalogFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });
        var offers = Root + "hotel-extra-offers";
        using var anonymous = await client.GetAsync(offers);
        Assert.AreEqual(HttpStatusCode.Unauthorized, anonymous.StatusCode);

        client.DefaultRequestHeaders.Add("TestRole", AuthorizationRoles.CatalogReader);
        using var forbidden = await client.PostAsJsonAsync(offers, new
        {
        });
        Assert.AreEqual(HttpStatusCode.Forbidden, forbidden.StatusCode);
        var denied = await forbidden.Content.ReadFromJsonAsync<JsonElement>();
        Assert.IsTrue(denied.TryGetProperty("Code", out _));
        Assert.IsTrue(denied.TryGetProperty("TraceId", out _));
        using var list = await client.GetAsync(offers + "?filter.hotelId=31&sortBy=hotelId&sortDirection=1&page=2&pageSize=500");
        Assert.AreEqual(HttpStatusCode.OK, list.StatusCode);
        var page = await list.Content.ReadFromJsonAsync<JsonElement>();
        Assert.AreEqual(100, page.GetProperty("PageSize").GetInt32());
        Assert.AreEqual(2, page.GetProperty("Page").GetInt32());
        Assert.AreEqual(31, factory.Offers.Query!.Filter.HotelId);
        Assert.AreEqual(SortDirection.Desc, factory.Offers.Query.SortDirection);
        Assert.AreEqual("hotelId", factory.Offers.Query.SortBy);

        using var malformed = await client.GetAsync(offers + "?filter.hotelId=oops");
        await AssertValidation(malformed);
        client.DefaultRequestHeaders.Remove("TestRole");
        client.DefaultRequestHeaders.Add("TestRole", AuthorizationRoles.CatalogEditor);
        using var invalid = await client.PutAsJsonAsync(Root + "visa-deadlines/1", new
        {
        });
        var error = await AssertValidation(invalid);
        Assert.IsTrue(error.GetProperty("Details").TryGetProperty("Revision", out _));
    }

    [TestMethod]
    public async Task Variant_creation_returns_location_and_lookup_preserves_the_response_shape()
    {
        await using var factory = new CatalogFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });
        client.DefaultRequestHeaders.Add("TestRole", AuthorizationRoles.CatalogEditor);
        var url = Root + "service-items/17/variants";
        var body = new
        {
            ServiceTypeId = 6,
            Revision = 1,
            Values = Array.Empty<object>()
        };
        using var created = await client.PostAsJsonAsync(url, body);
        Assert.AreEqual(HttpStatusCode.Created, created.StatusCode);
        Assert.AreEqual(url + "/42", created.Headers.Location!.AbsolutePath);
        using var existing = await client.PostAsJsonAsync(url, body);
        Assert.AreEqual(HttpStatusCode.OK, existing.StatusCode);
        Assert.AreEqual(await created.Content.ReadAsStringAsync(), await existing.Content.ReadAsStringAsync());
    }

    private static async Task<JsonElement> AssertValidation(HttpResponseMessage response)
    {
        Assert.AreEqual(HttpStatusCode.BadRequest, response.StatusCode);
        var error = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.AreEqual("validation_error", error.GetProperty("Code").GetString());
        Assert.IsFalse(string.IsNullOrWhiteSpace(error.GetProperty("TraceId").GetString()));
        Assert.IsTrue(error.TryGetProperty("Details", out _));
        return error;
    }

    private sealed class CatalogFactory : WebApplicationFactory<TourCore.Admin.Api.Program>
    {
        public OffersHandler Offers { get; } = new();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(
                new Dictionary<string, string?>
                {
                    ["ConnectionStrings:TourCoreDb"] = "Host=localhost;Database=model_only;Username=model_only",
                    ["Authentication:Jwt:Authority"] = "https://identity.invalid",
                    ["Authentication:Jwt:Audience"] = "TourCore.Admin.Api"
                }));
            builder.ConfigureTestServices(services =>
            {
                services.AddAuthentication(options =>
                {
                    options.DefaultAuthenticateScheme = "Test";
                    options.DefaultChallengeScheme = "Test";
                    options.DefaultForbidScheme = "Test";
                }).AddScheme<AuthenticationSchemeOptions, TestIdentity>("Test", _ => { });
                services.AddSingleton<IQueryHandler<GetHotelExtraOffersQuery, PagedResponseDto<HotelExtraOfferDto>>>(Offers);
                services.AddSingleton<ICommandHandler<ResolveVariantCommand, ResolveVariantResult>, ResolveHandler>();
            });
        }
    }

    private sealed class TestIdentity : AuthenticationHandler<AuthenticationSchemeOptions>
    {
        public TestIdentity(IOptionsMonitor<AuthenticationSchemeOptions> options, ILoggerFactory logger, UrlEncoder encoder)
            : base(options, logger, encoder)
        {
        }

        protected override Task<AuthenticateResult> HandleAuthenticateAsync()
        {
            if (!Request.Headers.TryGetValue("TestRole", out var role))
                return Task.FromResult(AuthenticateResult.NoResult());
            var identity = new ClaimsIdentity([new Claim(ClaimTypes.Role, role.ToString())], Scheme.Name);
            var ticket = new AuthenticationTicket(new ClaimsPrincipal(identity), Scheme.Name);
            return Task.FromResult(AuthenticateResult.Success(ticket));
        }
    }

    private sealed class OffersHandler : IQueryHandler<GetHotelExtraOffersQuery, PagedResponseDto<HotelExtraOfferDto>>
    {
        public GetHotelExtraOffersQuery? Query
        {
            get; private set;
        }

        public Task<PagedResponseDto<HotelExtraOfferDto>> Handle(GetHotelExtraOffersQuery query, CancellationToken cancellationToken)
        {
            Query = query;
            return Task.FromResult(new PagedResponseDto<HotelExtraOfferDto>([], query.Page, query.PageSize, 0));
        }
    }

    private sealed class ResolveHandler : ICommandHandler<ResolveVariantCommand, ResolveVariantResult>
    {
        private bool _created;

        public Task<ResolveVariantResult> Handle(ResolveVariantCommand command, CancellationToken cancellationToken)
        {
            var variant = new ServiceVariantDto { Id = 42, ServiceItemId = command.ServiceItemId, Values = [] };
            var result = new ResolveVariantResult(new VariantResultDto(2, variant), !_created);
            _created = true;
            return Task.FromResult(result);
        }
    }
}
