using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3.RabbitMQ.Service.Bus.Event.Core
{
    public class IntegrationEvent
    {
        public Guid ID { get; private set; } = Guid.NewGuid( );
        public DateTime DateCreated { get; private set; } = DateTime.Now;

    }
}
