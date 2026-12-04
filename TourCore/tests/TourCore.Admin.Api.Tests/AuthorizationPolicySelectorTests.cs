using Microsoft.VisualStudio.TestTools.UnitTesting;
using TourCore.Admin.Api.Infrastructure;

namespace TourCore.Admin.Api.Tests;

[TestClass]
public sealed class AuthorizationPolicySelectorTests
{
    private const string ProductNamespace = "TourCore.Admin.Api.Controllers.Tours";
    private const string CatalogNamespace = "TourCore.Admin.Api.Controllers.Hotels";
    private const string FinanceNamespace = "TourCore.Admin.Api.Controllers.Finance";

    [TestMethod]
    public void Product_controllers_use_product_policies()
    {
        Assert.AreEqual(
            AuthorizationPolicies.ProductRead,
            ControllerAuthorizationPolicySelector.ReadPolicy(ProductNamespace));
        Assert.AreEqual(
            AuthorizationPolicies.ProductWrite,
            ControllerAuthorizationPolicySelector.MutationPolicy(ProductNamespace, Methods("POST")));
        Assert.AreEqual(
            AuthorizationPolicies.ProductDelete,
            ControllerAuthorizationPolicySelector.MutationPolicy(ProductNamespace, Methods("DELETE")));
    }

    [TestMethod]
    public void Catalog_controllers_use_catalog_policies()
    {
        Assert.AreEqual(
            AuthorizationPolicies.CatalogRead,
            ControllerAuthorizationPolicySelector.ReadPolicy(CatalogNamespace));
        Assert.AreEqual(
            AuthorizationPolicies.CatalogWrite,
            ControllerAuthorizationPolicySelector.MutationPolicy(CatalogNamespace, Methods("PUT")));
        Assert.AreEqual(
            AuthorizationPolicies.CatalogDelete,
            ControllerAuthorizationPolicySelector.MutationPolicy(CatalogNamespace, Methods("DELETE")));
    }

    [TestMethod]
    public void Finance_mutations_use_finance_policy()
    {
        Assert.AreEqual(
            AuthorizationPolicies.CatalogFinanceWrite,
            ControllerAuthorizationPolicySelector.MutationPolicy(FinanceNamespace, Methods("PATCH")));
    }

    [TestMethod]
    public void Read_only_actions_do_not_add_mutation_policy()
    {
        Assert.IsNull(
            ControllerAuthorizationPolicySelector.MutationPolicy(ProductNamespace, Methods("GET")));
    }

    private static IReadOnlySet<string> Methods(params string[] values) =>
        values.ToHashSet(StringComparer.OrdinalIgnoreCase);
}
