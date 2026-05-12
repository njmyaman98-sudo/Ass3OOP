using Ass3OOP;

Console.WriteLine("Enter Delivery Type (1-Drone, 2-Car, 3-Bike):");
int deliveryType = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Enter Distance:");
decimal distance = Convert.ToDecimal(Console.ReadLine());

DeliveryService deliveryService;

switch (deliveryType)
{
    case 1:
        deliveryService = new DroneDelivery(distance);
        break;
    case 2:
        deliveryService = new CarDelivery(distance);
        break;
    case 3:
        deliveryService = new BikeDelivery(distance);
        break;
    default:
        Console.WriteLine("Invalid delivery type.");
        return;
}
deliveryService.calculateDeliveryCost();
