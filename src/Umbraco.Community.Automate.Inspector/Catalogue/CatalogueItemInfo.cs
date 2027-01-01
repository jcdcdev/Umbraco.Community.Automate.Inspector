using Umbraco.Automate.Core.Settings;

namespace Umbraco.Community.Automate.Inspector.Catalogue;

public sealed class CatalogueItemInfo
{
    public required string Alias { get; init; }

    public required string Name { get; init; }

    public string? Description { get; init; }

    public string? Icon { get; init; }

    public EditableModelSchema? SettingsSchema { get; init; }
}
