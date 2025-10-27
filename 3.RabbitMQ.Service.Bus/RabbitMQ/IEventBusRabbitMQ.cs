using _3.RabbitMQ.Service.Bus.CommandBus;
using _3.RabbitMQ.Service.Bus.Event.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3.RabbitMQ.Service.Bus.RabbitMQ
{
    public interface IEventBusRabbitMQ
    {
        void Publish (IntegrationEvent @event);

        void Subscribe<T,TH> ()
            where T : IntegrationEvent
            where TH : IIntegrationEventHandler<T>;
    }
}
