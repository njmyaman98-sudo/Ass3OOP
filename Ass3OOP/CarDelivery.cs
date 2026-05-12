using System;
using System.Collections.Generic;
using System.Text;

namespace Ass3OOP
{
    public class CarDelivery : DeliveryService
    {
        public CarDelivery(decimal distance) : base(distance)
        {
        }

        public override void calculateDeliveryCost()
        {
            decimal cost = Distance * 1.5m;
            Console.WriteLine($"The delivery cost for car delivery is: {cost}");
        }
    }
}