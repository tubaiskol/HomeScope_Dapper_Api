using Microsoft.AspNetCore.SignalR;

namespace HomeScope_Dapper_Api.Hubs
{
    public class LiveNotifications(IHubContext<SignalRHub> hub, ILogger<LiveNotifications> logger)
    {
        public async Task ProductsChangedAsync(bool dealsChanged, int? productId = null)
        {
            await SendAsync(SignalRHub.ProductsPageGroup, SignalRHub.ProductsChangedEvent);
            if (dealsChanged)
            {
                await SendAsync(SignalRHub.DealsPageGroup, SignalRHub.DealsChangedEvent);
            }
            if (productId.HasValue)
            {
                await SendAsync(SignalRHub.ProductGroup(productId.Value), SignalRHub.ProductChangedEvent);
            }
        }

        public Task MessagesChangedAsync()
            => SendAsync(SignalRHub.MessagesGroup, SignalRHub.MessagesChangedEvent);

        public Task TasksChangedAsync()
            => SendAsync(SignalRHub.TasksGroup, SignalRHub.TasksChangedEvent);

        private async Task SendAsync(string group, string eventName)
        {
            try
            {
                await hub.Clients.Group(group).SendAsync(eventName);
            }
            catch (Exception exception)
            {
                logger.LogWarning(exception, "Could not send {EventName} after a successful write.", eventName);
            }
        }
    }
}
