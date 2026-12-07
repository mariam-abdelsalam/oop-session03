using System;

namespace SmartDelivery
{
    // Static class: cannot be instantiated, it just groups a utility method.
    public static class DeliveryHelper
    {
        // The parameter's declared type is Shipment (fixed at compile time), but the call
        // shipment.PrintShipment() runs the override of the object's REAL type
        // (Standard / Express / International) at runtime = dynamic binding.
        public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment();
            Console.WriteLine();
            Console.WriteLine($"{shipment.ShipmentType} Printed Successfully.");
        }
    }
}
