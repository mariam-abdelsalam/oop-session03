using System;

namespace SmartDelivery
{
    public class ExpressShipment : Shipment
    {
        private decimal _extraFee;

        // ExtraFee must be >= 0
        public decimal ExtraFee
        {
            get => _extraFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Extra fee cannot be negative.");
                _extraFee = value;
            }
        }

        // Constructor chaining to Shipment, then initialize ExtraFee
        public ExpressShipment(string trackingCode, string description, decimal weight,
                               decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public override string ShipmentType => "Express Shipment";

        // OVERRIDE: DeliveryFee + (Weight x 5) + ExtraFee
        public override decimal EstimatedCost => base.EstimatedCost + ExtraFee;

        // OVERRIDE print: base fields + Extra Fee + Estimated Cost
        public override void PrintShipment()
        {
            Console.WriteLine(ShipmentType);
            Console.WriteLine();
            PrintBaseFields();
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }
}
