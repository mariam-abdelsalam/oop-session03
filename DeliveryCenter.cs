using System;

namespace SmartDelivery
{
    public class DeliveryCenter
    {
        private const int MaxShipments = 20;

        // private array of the BASE type: it can hold any child type (upcasting)
        private Shipment[] _shipments = new Shipment[MaxShipments];
        private int _count = 0;
        private string _centerName;

        public string CenterName
        {
            get => _centerName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Center name cannot be empty.");
                _centerName = value;
            }
        }

        // AGGREGATION: the center only HOLDS A REFERENCE to a Driver that was created
        // elsewhere. The center neither creates nor owns it: if the center is
        // discarded, the Driver object still lives on.
        public Driver Driver { get; set; }

        public int Count => _count;

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
        }

        // ---------- Indexers (kept from Assignment 02) ----------
        public Shipment this[int index]
        {
            get
            {
                if (index < 0 || index >= _count)
                    throw new IndexOutOfRangeException("Invalid index.");
                return _shipments[index];
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                int i = FindIndex(trackingCode);
                return i >= 0 ? _shipments[i] : null;
            }
        }

        private int FindIndex(string trackingCode)
        {
            for (int i = 0; i < _count; i++)
                if (_shipments[i].TrackingCode == trackingCode)
                    return i;
            return -1;
        }

        // ---------- AddShipment / RemoveShipment (kept from Assignment 02) ----------
        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null || _count >= MaxShipments) return false;
            if (FindIndex(shipment.TrackingCode) >= 0) return false;

            _shipments[_count++] = shipment;
            return true;
        }

        public bool RemoveShipment(string trackingCode)
        {
            int index = FindIndex(trackingCode);
            if (index < 0) return false;

            for (int i = index; i < _count - 1; i++)
                _shipments[i] = _shipments[i + 1];

            _shipments[--_count] = null;
            return true;
        }

        // ---------- MODIFIED: PrintAllShipments ----------
        // No "if (s is ExpressShipment) ..." type checks. Each iteration makes the
        // same call, and the runtime picks the right override for each object:
        // that is dynamic binding.
        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");
            Console.WriteLine();
            Console.WriteLine($"Driver : {(Driver != null ? Driver.FullName : "Not assigned")}");
            Console.WriteLine();
            Console.WriteLine("------------------------------------------");
            Console.WriteLine();

            for (int i = 0; i < _count; i++)
            {
                _shipments[i].PrintShipment();   // dynamic binding
                Console.WriteLine();
                Console.WriteLine("------------------------------------------");
                Console.WriteLine();
            }
        }
    }
}
