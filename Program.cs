using System;

namespace SmartDelivery
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // a. Create a Driver (independent object -> Aggregation)
            Driver driver = new Driver(1, "Ahmed Mohamed", "01000000000");

            // b. Create a DeliveryCenter
            DeliveryCenter center = new DeliveryCenter("Cairo Center");

            // c. Assign the Driver to the center (the center only references it)
            center.Driver = driver;

            // d, e, f. Create one shipment of each type
            // (each DeliveryAddress is created for, and owned by, its shipment -> Composition)
            StandardShipment standard = new StandardShipment(
                "SH001", "Laptop", 3m, 80m, new DeliveryAddress("Tahrir St", "Cairo"));

            ExpressShipment express = new ExpressShipment(
                "SH002", "Mobile Phone", 2m, 60m, new DeliveryAddress("Nasr City St", "Cairo"), 30m);

            InternationalShipment international = new InternationalShipment(
                "SH003", "Television", 8m, 120m, new DeliveryAddress("Berliner Str", "Berlin"),
                "Germany", 100m);

            // g. Add all shipments (a child object is accepted where a Shipment is expected)
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // h. Print everything: dynamic binding inside PrintAllShipments()
            center.PrintAllShipments();

            // i. DeliveryHelper: one static method, the correct override runs for each object
            Console.WriteLine("==========================================");
            Console.WriteLine("Printing Using DeliveryHelper...");
            Console.WriteLine("==========================================");
            Console.WriteLine();
            DeliveryHelper.PrintShipmentDetails(standard);
            Console.WriteLine();
            DeliveryHelper.PrintShipmentDetails(express);
            Console.WriteLine();
            DeliveryHelper.PrintShipmentDetails(international);
            Console.WriteLine();

            // j. Both versions of UpdateWeight() (method overloading)
            Console.WriteLine("==========================================");
            Console.WriteLine("Updating Weight...");
            Console.WriteLine("==========================================");
            Console.WriteLine();
            Console.WriteLine($"Original Weight : {standard.Weight} KG");
            standard.UpdateWeight(5m);          // overload 1 (one argument)
            Console.WriteLine($"Updated Weight : {standard.Weight} KG");
            standard.UpdateWeight(5m, 0.5m);    // overload 2 (weight + packing weight)
            Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");
            Console.WriteLine();

            // k. Shipment[] with mixed types, printed in a loop.
            // The declared type is Shipment, the real objects differ.
            Console.WriteLine("==========================================");
            Console.WriteLine("Printing Using Shipment[]...");
            Console.WriteLine("==========================================");
            Console.WriteLine();
            Shipment[] shipments = { standard, express, international };
            foreach (Shipment s in shipments)
            {
                s.PrintShipment();   // dynamic binding
                Console.WriteLine();
            }
            Console.WriteLine("==========================================");

            // l. Sealed class and sealed method
            Console.WriteLine();
            Console.WriteLine("Sealed Class / Sealed Method Demo");
            Console.WriteLine("------------------------------------------");

            CompletedShipment completed = new CompletedShipment(
                "SH004", "Keyboard", 1m, 20m, new DeliveryAddress("Zamalek St", "Cairo"));
            completed.PrintShipment();
            Console.WriteLine();

            // class PartialCompleted : CompletedShipment { }
            //   -> compile error CS0509: cannot derive from sealed type 'CompletedShipment'

            PriorityInternationalShipment priority = new PriorityInternationalShipment(
                "SH005", "Camera", 2m, 90m, new DeliveryAddress("Rue de Rivoli", "Paris"),
                "France", 40m);

            // GenerateCustomsReport() is virtual in InternationalShipment:
            // the call below runs the sealed override in the Priority class.
            InternationalShipment asInternational = priority;
            asInternational.GenerateCustomsReport();

            // class SuperPriority : PriorityInternationalShipment
            // {
            //     public override void GenerateCustomsReport() { }
            //     // compile error CS0239: cannot override inherited member because it is sealed
            // }
        }
    }
}
