using System;
using System.Text;

namespace Csharp
{
    /*
    =====================  PART 01 : THEORETICAL ANSWERS  =====================

    Question 1
    a) DeliveryAddress is a struct (value type). Copying it copies ALL of its data,
       so the copy is completely independent. Modifying the copy does NOT change the original.
    b) Customer is a class (reference type). Copying the variable copies only the REFERENCE,
       so both variables point to the same object in memory. Modifying the object through one
       variable is visible through the other one.

    Question 2
    a) Problems from an encapsulation perspective:
       1. All fields are public, so any code can read and change them directly.
       2. No validation: Weight or DeliveryFee can be negative or zero, and Description can be null or empty.
       3. The class cannot protect its own state or enforce rules (e.g. a read-only tracking code).
       4. Internal data is exposed, so changing the internal design later would break all outside code.
    b) Private fields hide the data, and public properties become the only controlled access to it.
       A property can validate in its setter, be read-only or have a private setter, keep the previous
       valid value when the input is invalid, and compute values on request. The class stays always valid.
    ===========================================================================
    */

    // ---------------------------- 1. DeliveryAddress struct ----------------------------
    public struct DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;

        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{BuildingNumber} {Street}, {City}";
        }
    }

    // ---------------------------- 2, 3, 4. Shipment class ----------------------------
    public class Shipment
    {
        // Private fields with valid starting values, so an invalid assignment keeps a valid value
        private string _trackingCode = "UNKNOWN";
        private string _description = "Unknown";
        private double _weight = 1;
        private decimal _deliveryFee = 50;

        // Read-only from outside the class
        public string TrackingCode
        {
            get { return _trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _trackingCode = value;
                }
            }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _description = value;
                }
            }
        }

        public double Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                {
                    _weight = value;
                }
            }
        }

        // Public getter, private setter
        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    _deliveryFee = value;
                }
            }
        }

        public DeliveryAddress Destination { get; set; }

        // Calculated when requested, not stored in a field
        public decimal EstimatedCost
        {
            get { return DeliveryFee + (decimal)(Weight * 5); }
        }

        // Constructor 1: default values
        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress("Unknown", "Unknown", 0);
        }

        // Constructor 2: all values
        public Shipment(string trackingCode, string description, double weight,
                        decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }

    // ---------------------------- 5. DeliveryCenter class ----------------------------
    public class DeliveryCenter
    {
        private Shipment?[] _shipments = new Shipment?[10];

        // Integer indexer
        public Shipment? this[int index]
        {
            get
            {
                if (index < 0 || index >= _shipments.Length)
                {
                    return null;
                }
                return _shipments[index];
            }
            set
            {
                if (index >= 0 && index < _shipments.Length)
                {
                    _shipments[index] = value;
                }
            }
        }

        // String indexer (get only)
        public Shipment? this[string trackingCode]
        {
            get
            {
                foreach (Shipment? shipment in _shipments)
                {
                    if (shipment != null && shipment.TrackingCode == trackingCode)
                    {
                        return shipment;
                    }
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }
            return false; // the center is full
        }
    }

    // ---------------------------- 6. Main ----------------------------
    internal class Program
    {
        static void Main(string[] args)
        {
            // a) Create a DeliveryCenter
            DeliveryCenter center = new DeliveryCenter();

            // b) + c) Read three shipments and add them
            for (int i = 1; i <= 3; i++)
            {
                Console.WriteLine($"Enter Shipment {i} Data");

                string trackingCode = ReadText("Tracking Code: ");
                string description = ReadText("Description: ");
                double weight = ReadDouble("Weight: ");
                decimal fee = ReadDecimal("Delivery Fee: ");
                string city = ReadText("City: ");
                string street = ReadText("Street: ");
                int building = ReadInt("Building Number: ");

                DeliveryAddress address = new DeliveryAddress(city, street, building);
                Shipment shipment = new Shipment(trackingCode, description, weight, fee, address);

                if (center.AddShipment(shipment))
                {
                    Console.WriteLine("Shipment added successfully.");
                }
                else
                {
                    Console.WriteLine("The delivery center is full.");
                }
                Console.WriteLine();
            }

            // d) Print the three shipments using the integer indexer
            Console.WriteLine("--- All Shipments ---");
            for (int i = 0; i < 3; i++)
            {
                Shipment? shipment = center[i];
                if (shipment != null)
                {
                    shipment.PrintShipment();
                    Console.WriteLine();
                }
            }

            // e) + f) + g) Search by tracking code using the string indexer
            Console.Write("Enter a tracking code to search: ");
            string searchCode = Console.ReadLine() ?? "";
            Shipment? found = center[searchCode];

            if (found != null)
            {
                Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            // h) Struct copy behavior
            Console.WriteLine();
            Console.WriteLine("--- Struct Copy Test ---");
            DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress copy = original;   // copies the whole value
            copy.Street = "Makram Ebeid Street";
            copy.BuildingNumber = 20;

            Console.WriteLine($"Original Address: {original.GetFullAddress()}");
            Console.WriteLine($"Copied Address: {copy.GetFullAddress()}");
        }

        // ---------- Helper methods that keep asking until the input is valid ----------
        static string ReadText(string message)
        {
            while (true)
            {
                Console.Write(message);
                string? input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }
                Console.WriteLine("Value cannot be empty. Try again.");
            }
        }

        static double ReadDouble(string message)
        {
            while (true)
            {
                Console.Write(message);
                if (double.TryParse(Console.ReadLine(), out double value) && value > 0)
                {
                    return value;
                }
                Console.WriteLine("Enter a number greater than 0.");
            }
        }

        static decimal ReadDecimal(string message)
        {
            while (true)
            {
                Console.Write(message);
                if (decimal.TryParse(Console.ReadLine(), out decimal value) && value > 0)
                {
                    return value;
                }
                Console.WriteLine("Enter a number greater than 0.");
            }
        }

        static int ReadInt(string message)
        {
            while (true)
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
                {
                    return value;
                }
                Console.WriteLine("Enter a whole number greater than 0.");
            }
        }
    }
}