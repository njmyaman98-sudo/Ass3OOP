using System;
using System.Collections.Generic;
using System.Text;

namespace Ass3OOP
{
    public class DroneDelivery : DeliveryService
    {
        public DroneDelivery(decimal distance) : base(distance)
        {
        }

        public override void calculateDeliveryCost()
        {
            decimal cost = Distance * 3m; // Example cost calculation for drone delivery
            Console.WriteLine($"The delivery cost for drone delivery is: {cost}");
        }
    }
}
