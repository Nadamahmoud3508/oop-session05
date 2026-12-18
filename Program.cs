
using System;
using Assignment01S01;
using Assignment01s01;
using Assignment02S02;

namespace Assignment04S04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 - Theoretical Questions

            // Q1: Abstraction

            // a. Abstraction is the process of hiding implementation
            // details and showing only the functionality to the user.

            // b. It reduces complexity, hides unnecessary details,
            // and makes code easier to maintain and extend.


            // Q2: Abstract Classes vs. Interfaces

            // a. An abstract class can contain abstract and concrete
            // methods, fields, constructors, and properties.
            // An interface defines a contract that classes implement.
            // A class can inherit from only one class but can
            // implement multiple interfaces.

            // b. We choose an interface when different classes
            // need to share the same behavior or contract.

            // c. No, a class cannot inherit from multiple classes
            // in C#, but it can implement multiple interfaces.

            #endregion


            #region Part 02 - Practical

            // 1. Create Delivery Addresses

            DeliveryAddress address1 =
                new DeliveryAddress("Fayoum", "El-Gomhoria", 10);

            DeliveryAddress address2 =
                new DeliveryAddress("Cairo", "Nasr City", 20);

            DeliveryAddress address3 =
                new DeliveryAddress("Alexandria", "Corniche", 30);


            // 2. Create Shipments

            StandardShipment standard =
                new StandardShipment(
                    "SH001", "Books", 5m, 70m, address1);

            ExpressShipment express =
                new ExpressShipment(
                    "SH002", "Laptop", 4m, 60m, 20m, address2);

            InternationalShipment international =
                new InternationalShipment(
                    "SH003", "Mobile", 10m, 100m,
                    address3, "USA", 110m);


            // 3. Create Delivery Center

            DeliveryCenter center =
                new DeliveryCenter("Main Center");


            // 4. Add Shipments

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);


            // 5. Print All Shipments

            Console.WriteLine("===== All Shipments =====");
            center.PrintAllShipments();


            // 6. Print Tracking Statuses

            Console.WriteLine("===== Tracking Statuses =====");
            center.PrintTrackingStatuses();


            // 7. Create Delivery Report

            DeliveryReport report = new DeliveryReport();


            // 8. Create ITrackable Array

            ITrackable[] trackables =
            {
                standard,
                express,
                international
            };

            Console.WriteLine("===== Tracking Report =====");

            foreach (ITrackable item in trackables)
            {
                report.PrintShipment(item);
            }


            // 9. Create IInsurable Array

            IInsurable[] insurables =
            {
                standard,
                express,
                international
            };

            Console.WriteLine("===== Insurance Report =====");

            foreach (IInsurable item in insurables)
            {
                report.PrintInsurance(item);
            }

            #endregion
        }
    }
}

