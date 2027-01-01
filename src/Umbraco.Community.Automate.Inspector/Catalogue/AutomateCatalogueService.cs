using Umbraco.Automate.Core.Actions;
using Umbraco.Automate.Core.Connections;
using Umbraco.Automate.Core.ControlFlow;
using Umbraco.Automate.Core.Notifications.Channels;
using Umbraco.Automate.Core.StepTypes;
using Umbraco.Automate.Core.Triggers;
using Umbraco.Automate.Core.Triggers.Webhooks;
using Umbraco.Automate.Web.Api.Management.Catalogue.Models;
using Umbraco.Cms.Core.Mapping;

namespace Umbraco.Community.Automate.Inspector.Catalogue;

public sealed class AutomateCatalogueService(
    ActionCollection actions,
    TriggerCollection triggers,
    ControlFlowCollection controlFlows,
    ConnectionTypeCollection connections,
    NotificationChannelCollection notificationChannels,
    WebhookAuthenticatorCollection webhookAuthenticators,
    IUmbracoMapper mapper) : IAutomateCatalogueService
{
    public IReadOnlyList<CatalogueStepTypeModel> GetActions() =>
        actions.Select(action => MapStepType<IAction, ActionItemResponseModel>(action)).ToList();

    public IReadOnlyList<CatalogueStepTypeModel> GetTriggers() =>
        triggers.Select(trigger => MapStepType<ITrigger, TriggerItemResponseModel>(trigger)).ToList();

    public IReadOnlyList<CatalogueStepTypeModel> GetControlFlows() =>
        controlFlows.Select(controlFlow => MapStepType<IControlFlow, ControlFlowItemResponseModel>(controlFlow)).ToList();

    public IReadOnlyList<ConnectionTypeItemResponseModel> GetConnections() =>
        mapper.MapEnumerable<IConnectionType, ConnectionTypeItemResponseModel>(connections).ToList();

    public IReadOnlyList<NotificationChannelItemResponseModel> GetNotificationChannels() =>
        mapper.MapEnumerable<INotificationChannel, NotificationChannelItemResponseModel>(notificationChannels).ToList();

    public IReadOnlyList<WebhookAuthenticatorItemResponseModel> GetWebhookAuthenticators() =>
        mapper.MapEnumerable<IWebhookAuthenticator, WebhookAuthenticatorItemResponseModel>(webhookAuthenticators).ToList();

    public CatalogueStepTypeModel? GetAction(string alias)
    {
        var action = actions.GetByAlias(alias);
        return action is null ? null : MapStepType<IAction, ActionItemResponseModel>(action);
    }

    public CatalogueStepTypeModel? GetTrigger(string alias)
    {
        var trigger = triggers.GetByAlias(alias);
        return trigger is null ? null : MapStepType<ITrigger, TriggerItemResponseModel>(trigger);
    }

    public CatalogueStepTypeModel? GetControlFlow(string alias)
    {
        var controlFlow = controlFlows.GetByAlias(alias);
        return controlFlow is null ? null : MapStepType<IControlFlow, ControlFlowItemResponseModel>(controlFlow);
    }

    public ConnectionTypeItemResponseModel? GetConnection(string alias)
    {
        var connection = connections.GetByAlias(alias);
        return connection is null ? null : mapper.Map<IConnectionType, ConnectionTypeItemResponseModel>(connection);
    }

    public NotificationChannelItemResponseModel? GetNotificationChannel(string alias)
    {
        var channel = notificationChannels.GetByAlias(alias);
        return channel is null ? null : mapper.Map<INotificationChannel, NotificationChannelItemResponseModel>(channel);
    }

    public WebhookAuthenticatorItemResponseModel? GetWebhookAuthenticator(string alias)
    {
        var authenticator = webhookAuthenticators.GetByAlias(alias);
        return authenticator is null
            ? null
            : mapper.Map<IWebhookAuthenticator, WebhookAuthenticatorItemResponseModel>(authenticator);
    }

    private CatalogueStepTypeModel MapStepType<TSource, TResponse>(TSource source)
        where TSource : IStepType
        where TResponse : StepTypeItemResponseModel
    {
        var response = mapper.Map<TSource, TResponse>(source)
            ?? throw new InvalidOperationException(
                $"Unable to map '{source.Alias}' to catalogue response model '{typeof(TResponse).Name}'.");

        return new CatalogueStepTypeModel(response, source.RequiredSections, source.RequiredPermissions);
    }
}
