using System;
using System.Collections.Generic;
using System.Text;

namespace Ass3OOP
{
    public abstract class DeliveryService : IDelivery
    {
        public DeliveryService(decimal distance)
        {
            Distance = distance;
        }

        public decimal Distance { get; }
        public abstract void calculateDeliveryCost();
    }
}

    

