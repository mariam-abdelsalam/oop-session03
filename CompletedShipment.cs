using System;

namespace SmartDelivery
{
    // SEALED CLASS: nobody can inherit from CompletedShipment.
    // Makes sense: a completed shipment is final and should not be extended.
    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode, string description, decimal weight,
                                 decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override string ShipmentType => "Completed Shipment";

        public override void PrintShipment()
        {
            Console.WriteLine(ShipmentType);
            Console.WriteLine();
            PrintBaseFields();
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }
}
