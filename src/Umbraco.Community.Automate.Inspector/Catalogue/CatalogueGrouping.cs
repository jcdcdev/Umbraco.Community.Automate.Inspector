namespace Umbraco.Community.Automate.Inspector.Catalogue;

public static class CatalogueGrouping
{
    public const string All = "All";
    public const string Ungrouped = "Ungrouped";

    public static string Normalize(string? group) =>
        string.IsNullOrWhiteSpace(group) ? Ungrouped : group.Trim();
}
