using System;
using System.Collections.Generic;
using System.Text;

namespace Ass3OOP
{
    public class BikeDelivery : DeliveryService
    {
        public BikeDelivery(decimal distance) : base(distance)
        {
        }

        public override void calculateDeliveryCost()
        {
            decimal cost = Distance * 0.5m;
            Console.WriteLine($"The delivery cost for bike delivery is: {cost}");
        }
    }
}
