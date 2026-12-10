using Microsoft.AspNetCore.SignalR;

namespace HomeScope_Dapper_Api.Hubs
{
    public class SignalRHub : Hub
    {
        public const string ProductsPageGroup = "products-page";
        public const string ProductsChangedEvent = "ProductsChanged";
        public const string DealsPageGroup = "deals-page";
        public const string DealsChangedEvent = "DealsChanged";
        public const string ProductChangedEvent = "ProductChanged";
        public const string MessagesGroup = "messages";
        public const string MessagesChangedEvent = "MessagesChanged";
        public const string TasksGroup = "tasks";
        public const string TasksChangedEvent = "TasksChanged";

        public Task SubscribeProducts()
            => Groups.AddToGroupAsync(Context.ConnectionId, ProductsPageGroup);

        public Task SubscribeDeals()
            => Groups.AddToGroupAsync(Context.ConnectionId, DealsPageGroup);

        public Task SubscribeProduct(int productId)
            => productId > 0
                ? Groups.AddToGroupAsync(Context.ConnectionId, ProductGroup(productId))
                : throw new HubException("Invalid property ID.");

        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
        public Task SubscribeMessages()
            => Groups.AddToGroupAsync(Context.ConnectionId, MessagesGroup);

        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "Admin")]
        public Task SubscribeTasks()
            => Groups.AddToGroupAsync(Context.ConnectionId, TasksGroup);

        public static string ProductGroup(int productId) => $"product:{productId}";
    }
}
