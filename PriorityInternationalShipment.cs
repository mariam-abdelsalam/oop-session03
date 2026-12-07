using System;

namespace SmartDelivery
{
    // Inherits from InternationalShipment (a 2-level hierarchy:
    // Shipment -> InternationalShipment -> PriorityInternationalShipment)
    public class PriorityInternationalShipment : InternationalShipment
    {
        // Constructor chaining to InternationalShipment
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight,
                                             decimal deliveryFee, DeliveryAddress destination,
                                             string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination,
                   destinationCountry, customsFee)
        {
        }

        public override string ShipmentType => "Priority International Shipment";

        // SEALED METHOD: "override sealed" = this override is the LAST one.
        // A class deriving from PriorityInternationalShipment can no longer
        // override GenerateCustomsReport().
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"[PRIORITY] Customs report for {TrackingCode} -> {DestinationCountry} (fast-tracked)");
        }
    }
}
