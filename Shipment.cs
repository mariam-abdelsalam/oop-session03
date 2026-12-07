using System;

namespace SmartDelivery
{
    // Base (parent) class of all shipment types.
    // ASSIGNMENT 03 CHANGES:
    //   * EstimatedCost stays a VIRTUAL property  -> children may override it
    //   * PrintShipment() is a VIRTUAL method      -> every child overrides it
    //   * UpdateWeight() has two overloads         -> Method Overloading
    public class Shipment
    {
        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;

        // ---------- Properties with validation (kept from Assignment 02) ----------
        public string TrackingCode
        {
            get => _trackingCode;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Tracking code cannot be empty.");
                _trackingCode = value;
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Description cannot be empty.");
                _description = value;
            }
        }

        public decimal Weight
        {
            get => _weight;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Weight must be greater than 0.");
                _weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get => _deliveryFee;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Delivery fee cannot be negative.");
                _deliveryFee = value;
            }
        }

        // COMPOSITION: the Shipment OWNS its DeliveryAddress.
        // DeliveryAddress is a struct (value type), so the shipment holds its own
        // private copy. The address is not shared with anyone and it exists only
        // as part of this shipment: it is created with it and dies with it.
        public DeliveryAddress Destination { get; set; }

        // ---------- Polymorphic members ----------

        // VIRTUAL property: base calculation = DeliveryFee + (Weight x 5).
        // ExpressShipment and InternationalShipment override it;
        // StandardShipment simply inherits it unmodified.
        public virtual decimal EstimatedCost => DeliveryFee + (Weight * 5);

        // Title shown when printing. Virtual so each child can supply its own name.
        public virtual string ShipmentType => "Shipment";

        // ---------- Constructors (Constructor Overloading, kept from A2) ----------
        public Shipment(string trackingCode, string description, decimal weight,
                        decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        // Overload without a fee. this(...) = constructor chaining inside the same class.
        public Shipment(string trackingCode, string description, decimal weight,
                        DeliveryAddress destination)
            : this(trackingCode, description, weight, 0m, destination)
        {
        }

        // ---------- Methods ----------

        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;
        }

        // METHOD OVERLOADING (compile-time / static binding):
        // same name, different parameter lists. The compiler picks the version
        // from the arguments at the call site.

        // Version 1: just replaces the weight.
        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }

        // Version 2: new weight PLUS the extra packing weight.
        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if (extraPackingWeight < 0)
                throw new ArgumentException("Packing weight cannot be negative.");
            Weight = newWeight + extraPackingWeight;
        }

        // Helper shared by all children so the 4 common lines are written once.
        protected void PrintBaseFields()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
        }

        // VIRTUAL method: base version prints the common fields.
        // Children override it to print their own extra fields (runtime / dynamic binding).
        public virtual void PrintShipment()
        {
            Console.WriteLine(ShipmentType);
            Console.WriteLine();
            PrintBaseFields();
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }
}
