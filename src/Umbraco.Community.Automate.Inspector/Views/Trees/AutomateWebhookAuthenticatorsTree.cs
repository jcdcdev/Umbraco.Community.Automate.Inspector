using JetBrains.Annotations;
using Umbraco.Cms.Core.Models;
using Umbraco.Community.Automate.Inspector.Catalogue;
using Umbraco.Community.SimpleTrees.Core.Models;

namespace Umbraco.Community.Automate.Inspector.Views.Trees;

[UsedImplicitly]
public class AutomateWebhookAuthenticatorsTree(IAutomateCatalogueService catalogue, ISimpleTreeContext context) : SimpleTree(context)
{
    public override int Weight => 5;
    public override string[] Menus => [nameof(AutomateMenu)];

    public async override Task<PagedModel<ISimpleTreeItem>> GetTreeRootAsync(int skip, int take, bool foldersOnly)
    {
        if (catalogue.GetWebhookAuthenticators().Count == 0)
        {
            return EmptyResult();
        }

        ISimpleTreeItem[] data = [CreateRootItem(CatalogueGrouping.All, CatalogueGrouping.All, hasChildren: true)];
        return new PagedModel<ISimpleTreeItem>(data.Length, data);
    }

    public async override Task<PagedModel<ISimpleTreeItem>> GetTreeChildrenAsync(
        string entityType,
        string parentUnique,
        int skip,
        int take,
        bool foldersOnly)
    {
        var authenticators = catalogue.GetWebhookAuthenticators();
        var data = authenticators
            .Select(x => CreateItem(x.Name, x.Alias, parentUnique, "icon-document", isFolder: false, hasChildren: false))
            .Skip(skip)
            .Take(take)
            .ToList();

        return new PagedModel<ISimpleTreeItem>(authenticators.Count, data);
    }

    public override string Name => "Webhook Authenticators";
}
