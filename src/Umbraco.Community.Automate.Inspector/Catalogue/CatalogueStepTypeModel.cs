using Umbraco.Automate.Core.Settings;
using Umbraco.Automate.Web.Api.Management.Catalogue.Models;

namespace Umbraco.Community.Automate.Inspector.Catalogue;

public sealed class CatalogueStepTypeModel(
    StepTypeItemResponseModel item,
    IReadOnlyList<string> requiredSections,
    IReadOnlyList<string> requiredPermissions)
{
    public StepTypeItemResponseModel Item { get; } = item;

    public string Alias => Item.Alias;

    public string Name => Item.Name;

    public string? Description => Item.Description;

    public string? Group => Item.Group;

    public string? Icon => Item.Icon;

    public string? ConnectionTypeAlias => Item.ConnectionTypeAlias;

    public EditableModelSchema? SettingsSchema => Item.SettingsSchema;

    public Dictionary<string, object?>? OutputSchema => Item.OutputSchema;

    public bool HasDynamicOutputSchema => Item.HasDynamicOutputSchema;

    public IList<StepOutcomeResponseModel> Outcomes => Item.Outcomes;

    public bool HasDynamicOutcomes => Item.HasDynamicOutcomes;

    public string Type => Item.Type;

    public IReadOnlyList<string> RequiredSections { get; } = requiredSections;

    public IReadOnlyList<string> RequiredPermissions { get; } = requiredPermissions;

    public bool SupportsManualRun => Item is TriggerItemResponseModel { SupportsManualRun: true };
}
