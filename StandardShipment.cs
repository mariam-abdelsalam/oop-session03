using System;

namespace SmartDelivery
{
    public class StandardShipment : Shipment
    {
        // Constructor chaining: base(...) initializes everything in Shipment,
        // so no initialization code is repeated here.
        public StandardShipment(string trackingCode, string description, decimal weight,
                                decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override string ShipmentType => "Standard Shipment";

        // EstimatedCost is NOT overridden: Standard uses the inherited calculation.

        // Override PrintShipment(): base fields + Estimated Cost only.
        public override void PrintShipment()
        {
            Console.WriteLine(ShipmentType);
            Console.WriteLine();
            PrintBaseFields();
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }
}
