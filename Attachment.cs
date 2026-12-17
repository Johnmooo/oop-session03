using System;

namespace SmartDelivery
{
    // ===== 5 - Class Relationships: Composition (DeliveryAddress cannot outlive its Shipment) =====
    public class DeliveryAddress
    {
        public string Street { get; set; }
        public string City { get; set; }

        public DeliveryAddress(string street, string city)
        {
            Street = street;
            City = city;
        }

        public override string ToString() => $"{Street}, {City}";
    }

    // ===== 5 - Class Relationships: Aggregation (Driver exists independently) =====
    public class Driver
    {
        public int DriverId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = fullName;
            PhoneNumber = phoneNumber;
        }
    }

    // ===== 1 - Update the Shipment Class =====
    public class Shipment
    {
        public string TrackingCode { get; set; }
        public string Description { get; set; }
        public double Weight { get; set; }
        public double DeliveryFee { get; set; }

        // Composition: created inside the shipment, owned by it
        public DeliveryAddress Address { get; private set; }

        public Shipment(string trackingCode, string description, double weight,
                        double deliveryFee, string street, string city)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Address = new DeliveryAddress(street, city);
        }

        // 1 - Virtual property: derived classes may override
        public virtual double EstimatedCost => DeliveryFee + (Weight * 5);

        // 1 - Method Overloading, version 1: update weight
        public void UpdateWeight(double newWeight)
        {
            Weight = newWeight;
        }

        // 1 - Method Overloading, version 2: update weight after adding extra packing weight
        public void UpdateWeight(double newWeight, double extraPackingWeight)
        {
            Weight = newWeight + extraPackingWeight;
        }

        // 1 - Virtual method: every child overrides it
        public virtual void PrintShipment()
        {
            Console.WriteLine("Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
        }
    }

    // ===== 2 - Constructor Chaining: every derived class calls base(...) =====
    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, double weight,
                                double deliveryFee, string street, string city)
            : base(trackingCode, description, weight, deliveryFee, street, city)
        {
        }

        // 3 - EstimatedCost (Standard): uses the inherited calculation, unmodified

        // 4 - Override PrintShipment() (Standard)
        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    public class ExpressShipment : Shipment
    {
        public double ExtraFee { get; set; }

        public ExpressShipment(string trackingCode, string description, double weight,
                               double deliveryFee, double extraFee, string street, string city)
            : base(trackingCode, description, weight, deliveryFee, street, city)
        {
            ExtraFee = extraFee;
        }

        // 3 - Override EstimatedCost (Express)
        public override double EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;

        // 4 - Override PrintShipment() (Express)
        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    public class InternationalShipment : Shipment
    {
        public string DestinationCountry { get; set; }
        public double CustomsFee { get; set; }

        public InternationalShipment(string trackingCode, string description, double weight,
                                     double deliveryFee, string destinationCountry, double customsFee,
                                     string street, string city)
            : base(trackingCode, description, weight, deliveryFee, street, city)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        // 3 - Override EstimatedCost (International)
        public override double EstimatedCost => DeliveryFee + (Weight * 5) + CustomsFee;

        // 4 - Override PrintShipment() (International)
        public override void PrintShipment()
        {
            Console.WriteLine("International Shipment");
            Console.WriteLine($"Tracking Code        : {TrackingCode}");
            Console.WriteLine($"Description          : {Description}");
            Console.WriteLine($"Weight               : {Weight} KG");
            Console.WriteLine($"Delivery Fee         : {DeliveryFee} EGP");
            Console.WriteLine($"Destination Country  : {DestinationCountry}");
            Console.WriteLine($"Customs Fee          : {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost       : {EstimatedCost} EGP");
        }

        // 9 - Virtual GenerateCustomsReport(): can be overridden further down the hierarchy
        public virtual void GenerateCustomsReport()
        {
            Console.WriteLine($"Customs report for {TrackingCode} -> {DestinationCountry}");
        }
    }

    // ===== 9 - Sealed Method (PriorityInternationalShipment) =====
    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode, string description, double weight,
                                             double deliveryFee, string destinationCountry, double customsFee,
                                             string street, string city)
            : base(trackingCode, description, weight, deliveryFee, destinationCountry, customsFee, street, city)
        {
        }

        // 'sealed override': this is the final version; no subclass may override it again
        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"[PRIORITY] Customs report for {TrackingCode} -> {DestinationCountry}");
        }
    }

    // ===== 8 - Sealed Class (CompletedShipment) =====
    public sealed class CompletedShipment : Shipment
    {
        public DateTime DeliveredOn { get; set; }

        public CompletedShipment(string trackingCode, string description, double weight,
                                 double deliveryFee, DateTime deliveredOn, string street, string city)
            : base(trackingCode, description, weight, deliveryFee, street, city)
        {
            DeliveredOn = deliveredOn;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Delivered On  : {DeliveredOn:yyyy-MM-dd}");
        }
    }

    // class SomethingElse : CompletedShipment { }   // ERROR: cannot inherit from a sealed class

    // ===== 6 - Update DeliveryCenter (Assignment 02 members kept) =====
    public class DeliveryCenter
    {
        private Shipment[] shipments;
        private int count;

        public string Name { get; set; }
        public Driver Driver { get; set; }   // 5 - Aggregation

        public DeliveryCenter(string name, int capacity = 10)
        {
            Name = name;
            shipments = new Shipment[capacity];
        }

        public void AddShipment(Shipment shipment)
        {
            if (count >= shipments.Length)
            {
                Console.WriteLine("Delivery center is full.");
                return;
            }
            shipments[count++] = shipment;
        }

        public void RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < count - 1; j++)
                        shipments[j] = shipments[j + 1];
                    shipments[--count] = null;
                    return;
                }
            }
            Console.WriteLine("Shipment not found.");
        }

        // Indexer by position
        public Shipment this[int index]
        {
            get => (index >= 0 && index < count) ? shipments[index] : null;
            set { if (index >= 0 && index < count) shipments[index] = value; }
        }

        // Indexer by tracking code
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < count; i++)
                    if (shipments[i].TrackingCode == trackingCode) return shipments[i];
                return null;
            }
        }

        // 6 - PrintAllShipments: Dynamic binding, no type checks, just one call per object
        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");
            Console.WriteLine($"Driver : {Driver?.FullName}");
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine("------------------------------------------");
                shipments[i].PrintShipment();
            }
        }
    }

    // ===== 7 - Create DeliveryHelper (static class) =====
    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment(); // the override matching the real type runs
        }
    }

    // ===== 10 - Main() Checklist =====
    internal class Program
    {
        static void Main()
        {
            Driver driver = new Driver(1, "Ahmed Mohamed", "01000000000");     // a
            DeliveryCenter center = new DeliveryCenter("Cairo Center");        // b
            center.Driver = driver;                                            // c

            var standard = new StandardShipment("SH001", "Laptop", 3, 80, "10 Tahrir St", "Cairo");              // d
            var express = new ExpressShipment("SH002", "Mobile Phone", 2, 60, 30, "5 Nile St", "Giza");         // e
            var international = new InternationalShipment("SH003", "Television", 8, 120, "Germany", 100,
                                                           "1 Main Str", "Berlin");                              // f

            center.AddShipment(standard);                                      // g
            center.AddShipment(express);
            center.AddShipment(international);

            center.PrintAllShipments();                                        // h

            Console.WriteLine("==========================================");
            Console.WriteLine("Printing Using DeliveryHelper...");
            DeliveryHelper.PrintShipmentDetails(standard);                     // i
            Console.WriteLine("Standard Shipment Printed Successfully.");
            DeliveryHelper.PrintShipmentDetails(express);
            Console.WriteLine("Express Shipment Printed Successfully.");
            DeliveryHelper.PrintShipmentDetails(international);
            Console.WriteLine("International Shipment Printed Successfully.");

            Console.WriteLine("==========================================");
            Console.WriteLine("Updating Weight...");                            // j
            Console.WriteLine($"Original Weight : {standard.Weight} KG");
            standard.UpdateWeight(5);
            Console.WriteLine($"Updated Weight : {standard.Weight} KG");
            standard.UpdateWeight(5, 0.5);
            Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");

            Console.WriteLine("==========================================");
            Console.WriteLine("Printing Using Shipment[]...");                  // k
            Shipment[] all = { standard, express, international };
            foreach (Shipment s in all)
            {
                s.PrintShipment();
                Console.WriteLine("------------------------------------------");
            }

            Console.WriteLine("==========================================");
            // l: sealed class and sealed method
            var completed = new CompletedShipment("SH004", "Book", 1, 30, DateTime.Today, "2 Alex St", "Alexandria");
            completed.PrintShipment();
            var priority = new PriorityInternationalShipment("SH005", "Camera", 2, 90, "France", 60, "3 Rue", "Paris");
            priority.GenerateCustomsReport();
            // class X : CompletedShipment {}  -> compile error (sealed class)
            // class Y : PriorityInternationalShipment { public override void GenerateCustomsReport() {} }
            //   -> compile error (sealed method)
        }
    }
}
