using RabbitMQ.Client;

namespace _3.RabbitMQ.Service.Bus.RabbitMQ
{
    public interface IRabbitMQPersistentConnection
    {
        bool IsConnected { get; }
        bool TryConnect();
        IModel CreateModel ();

    }
}
