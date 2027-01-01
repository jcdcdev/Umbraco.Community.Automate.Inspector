using JetBrains.Annotations;
using Umbraco.Cms.Core.Models;
using Umbraco.Community.Automate.Inspector.Catalogue;
using Umbraco.Community.SimpleTrees.Core.Models;

namespace Umbraco.Community.Automate.Inspector.Views.Trees;

[UsedImplicitly]
public class AutomateConnectionsTree(IAutomateCatalogueService catalogue, ISimpleTreeContext context) : SimpleTree(context)
{
    public override int Weight => 3;
    public override string[] Menus => [nameof(AutomateMenu)];

    public async override Task<PagedModel<ISimpleTreeItem>> GetTreeRootAsync(int skip, int take, bool foldersOnly)
    {
        var groups = catalogue.GetConnections()
            .Select(x => CatalogueGrouping.Normalize(x.Group))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(x => x)
            .ToList();

        var data = groups.Select(x => CreateRootItem(x, x, hasChildren: true)).ToList();
        return new PagedModel<ISimpleTreeItem>(data.Count, data);
    }

    public async override Task<PagedModel<ISimpleTreeItem>> GetTreeChildrenAsync(
        string entityType,
        string parentUnique,
        int skip,
        int take,
        bool foldersOnly)
    {
        var connections = catalogue.GetConnections()
            .Where(x => string.Equals(CatalogueGrouping.Normalize(x.Group), parentUnique, StringComparison.OrdinalIgnoreCase))
            .ToList();

        var total = connections.Count;
        var data = connections
            .Select(x => CreateItem(x.Name, x.Alias, parentUnique, x.Icon ?? "icon-document", isFolder: false, hasChildren: false))
            .Skip(skip)
            .Take(take)
            .ToList();

        return new PagedModel<ISimpleTreeItem>(total, data);
    }

    public override string Name => "Connections";
}
