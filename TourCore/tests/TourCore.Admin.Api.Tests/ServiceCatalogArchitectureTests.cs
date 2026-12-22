using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Admin.Api.Controllers;
using TourCore.Admin.Api.Controllers.Services;
using TourCore.Application.Services.HotelExtras.Commands;
using TourCore.Contracts.Services.HotelExtras;

namespace TourCore.Admin.Api.Tests;

[TestClass]
public sealed class ServiceCatalogArchitectureTests
{
    [TestMethod]
    public void Service_endpoints_bind_requests_from_catalog_contracts()
    {
        var controllers = typeof(HotelExtraTypesController).Assembly.ExportedTypes
            .Where(type => typeof(ControllerBase).IsAssignableFrom(type))
            .Where(type => type.GetCustomAttribute<RouteAttribute>()?.Template
                .StartsWith("api/v1/services", StringComparison.Ordinal) == true)
            .Except([typeof(ServiceTypesController), typeof(PartnersController), typeof(PartnerGroupsController)])
            .ToArray();

        Assert.IsTrue(controllers.Length >= 7);
        foreach (var controller in controllers)
        {
            var parameters = controller.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
                .SelectMany(method => method.GetParameters())
                .Where(parameter => parameter.IsDefined(typeof(FromBodyAttribute))
                    || parameter.IsDefined(typeof(FromQueryAttribute)));

            foreach (var parameter in parameters)
            {
                var request = parameter.ParameterType;
                Assert.AreEqual(typeof(HotelExtraTypeDto).Assembly, request.Assembly, parameter.Member.ToString());
                Assert.IsTrue(request.Name.EndsWith("Request", StringComparison.Ordinal), request.FullName);
            }
        }
    }

    [TestMethod]
    public void Service_commands_do_not_wrap_http_requests_and_updates_require_revision()
    {
        var commands = ServiceTypes("Commands").Where(type => type.Name.EndsWith("Command", StringComparison.Ordinal))
            .ToArray();
        CollectionAssert.Contains(commands, typeof(UpdateHotelExtraTypeCommand));
        foreach (var command in commands)
        {
            foreach (var property in command.GetProperties())
            {
                Assert.IsFalse(IsRequest(property.PropertyType), $"{command.Name}.{property.Name}");
            }

            if (command.Name.StartsWith("Update", StringComparison.Ordinal))
            {
                Assert.AreEqual(typeof(long), command.GetProperty("ExpectedRevision")?.PropertyType, command.Name);
                var createName = "Create" + command.Name["Update".Length..];
                Assert.IsTrue(commands.Any(type => type.Namespace == command.Namespace && type.Name == createName),
                    command.Name);
            }
        }
    }

    [TestMethod]
    public void Handler_dependencies_have_full_names()
    {
        var handlers = ServiceTypes("Handlers").Where(type => type.Name.EndsWith("Handler", StringComparison.Ordinal))
            .ToArray();
        Assert.IsTrue(handlers.Length > 0);
        foreach (var handler in handlers)
        {
            foreach (var field in handler.GetFields(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
            {
                var name = field.FieldType.Name.Split('`')[0];
                if (field.FieldType.IsInterface && name.StartsWith('I'))
                {
                    name = name[1..];
                }

                Assert.AreEqual($"_{char.ToLowerInvariant(name[0])}{name[1..]}", field.Name, handler.Name);
            }
        }
    }

    private static bool IsRequest(Type type)
    {
        return type.Name.EndsWith("Request", StringComparison.Ordinal)
            || type.IsArray && IsRequest(type.GetElementType()!)
            || type.GetGenericArguments().Any(IsRequest);
    }

    private static IEnumerable<Type> ServiceTypes(string folder)
    {
        return typeof(CreateHotelExtraTypeCommand).Assembly.GetTypes()
            .Where(type => type.Namespace?.StartsWith("TourCore.Application.Services.", StringComparison.Ordinal) == true
                && !type.Namespace.StartsWith("TourCore.Application.Services.ServiceTypes.", StringComparison.Ordinal)
                && type.Namespace.EndsWith("." + folder, StringComparison.Ordinal));
    }
}
