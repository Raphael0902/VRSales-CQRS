using System.Threading.Tasks;

using StorIA.Core.Domain.Entities;

namespace StorIA.Core.Application.Interfaces
{
    public interface IWebhookSender
    {
        Task<(bool success, int statusCode, string responseBody)> SendWebhookAsync(WebhookSubscription subscription, object payload);
    }
}
