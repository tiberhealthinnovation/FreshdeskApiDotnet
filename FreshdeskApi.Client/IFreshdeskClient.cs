using FreshdeskApi.Client.Agents;
using FreshdeskApi.Client.Attachments;
using FreshdeskApi.Client.Channel;
using FreshdeskApi.Client.Companies;
using FreshdeskApi.Client.Contacts;
using FreshdeskApi.Client.Conversations;
using FreshdeskApi.Client.CustomObjects;
using FreshdeskApi.Client.Groups;
using FreshdeskApi.Client.Me;
using FreshdeskApi.Client.Products;
using FreshdeskApi.Client.Roles;
using FreshdeskApi.Client.Solutions;
using FreshdeskApi.Client.TicketFields;
using FreshdeskApi.Client.Tickets;

namespace FreshdeskApi.Client;

public interface IFreshdeskClient
{
    public IFreshdeskTicketClient Tickets { get; }

    public IFreshdeskContactClient Contacts { get; }

    public IFreshdeskGroupClient Groups { get; }

    public IFreshdeskRoleClient Roles { get; }

    public IFreshdeskProductClient Products { get; }

    public IFreshdeskMeClient Me { get; }

    public IFreshdeskAgentClient Agents { get; }

    public IFreshdeskCompaniesClient Companies { get; }

    public IFreshdeskSolutionClient Solutions { get; }

    public IFreshdeskTicketFieldsClient TicketFields { get; }

    public IFreshdeskConversationsClient Conversations { get; }

    public IFreshdeskChannelApiClient ChannelApi { get; }

    public IFreshdeskAttachmentsClient Attachments { get; }

    public IFreshdeskCustomObjectClient CustomObjects { get; }
}
