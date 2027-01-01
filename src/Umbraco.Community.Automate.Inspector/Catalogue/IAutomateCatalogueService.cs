using Umbraco.Automate.Web.Api.Management.Catalogue.Models;

namespace Umbraco.Community.Automate.Inspector.Catalogue;

public interface IAutomateCatalogueService
{
    IReadOnlyList<CatalogueStepTypeModel> GetActions();

    IReadOnlyList<CatalogueStepTypeModel> GetTriggers();

    IReadOnlyList<CatalogueStepTypeModel> GetControlFlows();

    IReadOnlyList<ConnectionTypeItemResponseModel> GetConnections();

    IReadOnlyList<NotificationChannelItemResponseModel> GetNotificationChannels();

    IReadOnlyList<WebhookAuthenticatorItemResponseModel> GetWebhookAuthenticators();

    CatalogueStepTypeModel? GetAction(string alias);

    CatalogueStepTypeModel? GetTrigger(string alias);

    CatalogueStepTypeModel? GetControlFlow(string alias);

    ConnectionTypeItemResponseModel? GetConnection(string alias);

    NotificationChannelItemResponseModel? GetNotificationChannel(string alias);

    WebhookAuthenticatorItemResponseModel? GetWebhookAuthenticator(string alias);
}
