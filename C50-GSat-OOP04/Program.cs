using SmartDeliverySystem;
using System.Diagnostics.Contracts;

namespace C50_GSat_OOP04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region P01 Q1
            //   Q1 Abstraction
            //a)  What is Abstraction in Object - Oriented Programming?
            // Abstraction is an OOP concept that hides implementation details and shows only the essential features of an object.
            //b)  Why is abstraction considered one of the four pillars of OOP ?
            // Because it reduces complexity, hides unnecessary details, and makes code easier to maintain and extend.
            #endregion

            #region P01 Q2
            //  Q2 Abstract Classes vs. Interfaces
            //a)  What is the difference between an Abstract Class and an Interface?
            // -An Abstract Class can contain fields, constructors, implemented methods, and abstract methods.
            // - An Interface defines a contract that classes must implement.
            //b)  When would you choose an Interface instead of an Abstract Class?
            // When different classes need to share the same behavior contract but do not necessarily share the same parent class.
            //c)  Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
            //- A class can inherit from only one class, including an abstract class.
            // -A class can implement multiple interfaces.
            #endregion


            // 1. Create Driver
            Driver driver = new Driver(
                1, "Ahmed Ali", "01012345678");

            // 2. Create Delivery Center
            DeliveryCenter center =
                new DeliveryCenter("Cairo Center");

            center.Driver = driver;

            // 3. Create Standard Shipment
            StandardShipment standard =
                new StandardShipment(
                    "SH001",
                    "Laptop",
                    3,
                    80,
                    new DeliveryAddress("Cairo", "Nasr City", 10));

            // 4. Create Express Shipment
            ExpressShipment express =
                new ExpressShipment(
                    "SH002",
                    "Mobile",
                    2,
                    60,
                    new DeliveryAddress("Cairo", "Heliopolis", 15),
                    30);

            // 5. Create International Shipment
            InternationalShipment international =
                new InternationalShipment(
                    "SH003",
                    "Camera",
                    8,
                    120,
                    new DeliveryAddress("Berlin", "Main Street", 20),
                    "Germany",
                    100);

            // 6. Add Shipments to Delivery Center
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // 7. Print All Shipment Details
            center.PrintAllShipments();

            // 8. Print Tracking Status
            Console.WriteLine();
            Console.WriteLine("==========================================");

            center.PrintTrackingStatuses();

            Console.WriteLine("==========================================");

            // 9. Create Delivery Report
            DeliveryReport report = new DeliveryReport();

            // 10. Print Insurance
            Console.WriteLine();
            Console.WriteLine("Insurance");

            IInsurable[] insurableShipments =
            {
        standard,
        express,
        international
    };

            foreach (IInsurable shipment in insurableShipments)
            {
                report.PrintInsurance(shipment);
            }

            // 11. Interface Polymorphism - ITrackable Array
            Console.WriteLine();
            Console.WriteLine("ITrackable Array");

            ITrackable[] trackableShipments =
            {
        standard,
        express,
        international
    };

            foreach (ITrackable shipment in trackableShipments)
            {
                report.PrintShipment(shipment);
            }

            // 12. Test String Indexer
            Console.WriteLine();
            Console.WriteLine("Testing String Indexer");

            Shipment found = center["sh001"];

            if (found != null)
                Console.WriteLine($"Found: {found.Description}");
            else
                Console.WriteLine("Shipment not found.");

            // 13. Test UpdateWeight Overloading
            Console.WriteLine();
            Console.WriteLine("Testing UpdateWeight");

            standard.UpdateWeight(4);

            Console.WriteLine($"New Weight: {standard.Weight} KG");

            standard.UpdateWeight(4, 1);

            Console.WriteLine(
                $"Weight with Packing: {standard.Weight} KG");

            // 14. Test RemoveShipment
            Console.WriteLine();
            Console.WriteLine("Testing RemoveShipment");

            if (center.RemoveShipment("SH002"))
                Console.WriteLine("Shipment Removed Successfully.");
            else
                Console.WriteLine("Shipment Not Found.");

            // 15. Print Remaining Shipments
            Console.WriteLine();
            Console.WriteLine("Remaining Shipments");

            center.PrintAllShipments();

            // 16. Test Sealed Class
            CompletedShipment completed =
                new CompletedShipment(
                    "SH004",
                    "Computer",
                    4,
                    100,
                    new DeliveryAddress("Cairo", "Nasr City", 20));

            Console.WriteLine();
            Console.WriteLine("Sealed Class Demonstration");

            completed.PrintShipment();
            Console.WriteLine(completed.GetTrackingStatus());

            // 17. Test Sealed Method
            PriorityInternationalShipment priority =
                new PriorityInternationalShipment(
                    "SH005",
                    "Camera",
                    2,
                    80,
                    new DeliveryAddress("Cairo", "Heliopolis", 10),
                    "Germany",
                    50);

            Console.WriteLine();
            Console.WriteLine("Sealed Method Demonstration");

            priority.GenerateCustomsReport();

            Console.WriteLine();
            Console.WriteLine(
                "Interface Polymorphism Demonstrated Successfully.");

        }
    }
}
