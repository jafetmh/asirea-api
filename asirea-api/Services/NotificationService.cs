using asirea_api.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace asirea_api.Services
{
    public class NotificationService
    {
        private readonly IHubContext<AppHub> _hubContext;

        public NotificationService(IHubContext<AppHub> hubContext) { _hubContext = hubContext; }

        public async Task NotifyChange<T>(string action, T entity)
        {
            string eventName = $"{typeof(T).Name}{action}";
            await _hubContext.Clients.All.SendAsync(eventName, entity);
        }
    }
}
