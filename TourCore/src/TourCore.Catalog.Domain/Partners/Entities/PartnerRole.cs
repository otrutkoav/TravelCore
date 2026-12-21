namespace TourCore.Domain.Partners.Entities;

/// <summary>Деловая роль контрагента в каталоге.</summary>
public sealed class PartnerRole
{
    public const string Supplier = "Supplier";
    public const string Agent = "Agent";

    public int PartnerId { get; private set; }
    public string RoleCode { get; private set; }

    private PartnerRole()
    {
    }

    internal PartnerRole(string roleCode)
    {
        RoleCode = roleCode;
    }

    public static bool IsSupported(string code)
    {
        return code is Supplier or Agent;
    }
}
