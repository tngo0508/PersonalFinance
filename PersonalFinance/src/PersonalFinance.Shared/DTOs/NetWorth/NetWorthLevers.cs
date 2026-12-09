namespace PersonalFinance.Shared.DTOs.NetWorth;

/// <summary>The keys of <see cref="NetWorthLeverDto"/>.</summary>
public static class NetWorthLevers
{
    /// <summary>Save a set amount more each year.</summary>
    public const string SaveMore = "SaveMore";

    /// <summary>Spend a set amount less each year, which lowers the FI Target.</summary>
    public const string SpendLess = "SpendLess";

    /// <summary>Earn one percentage point more return.</summary>
    public const string ReturnUp = "ReturnUp";

    /// <summary>Earn one percentage point less return.</summary>
    public const string ReturnDown = "ReturnDown";
}
