using System;
using System.Threading.Tasks;

namespace StorIA.Core.Application.Interfaces
{
    public interface IMessageBroker
    {
        Task PublishAsync<T>(T message, string exchange, string routingKey) where T : class;
        void Subscribe<T>(string queue, Func<T, Task> handle) where T : class;
    }
}
