using System.Numerics;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Timers;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace RouteAssignment2
{
    public interface ITrackable
    {
        string GetTrackingStatus();
    }

    public interface IInsurable
    {
        decimal CalculateInsurance();
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 1 - Theoretical Questions

            #region Q1 Object Copying
            // a) The variable receives the same reference; both variables point to the same object.
            // b) No. No new object is created, only a second reference to the existing one.
            // c) Copying an object duplicates the object itself; copying a reference only duplicates the address.
            #endregion

            #region Q2 Shallow vs Deep Copy
            // a) A new object whose fields are copied bit-by-bit (MemberwiseClone).
            // b) A new object plus new copies of all the objects it references.
            // c) Only the reference is copied, so the copy and original share the same inner object.
            // d) The referenced objects are cloned too, so the copy has its own independent inner objects.
            // e) When the copy will be modified independently, e.g. changing a copied shipment's address
            //    must not change the original shipment's address.
            #endregion

            #region Q3 Static Members
            // a) A field that belongs to the type and is shared by all objects; an instance field is per object.
            // b) A method called on the type, not an object. No, it cannot directly access instance members.
            // c) A constructor that initializes static data; it runs automatically once, before first use of the type.
            // d) A class with only static members, marked static. No, it cannot be instantiated.
            #endregion

            #region Q4 Extension Methods
            // a) A static method that adds a method to an existing type without modifying or inheriting it.
            // b) The 'this' keyword.
            // c) In a non-generic, non-nested static class.
            // d) No, only public (and internal) members are accessible.
            #endregion

            #region Q5 Partial Classes and Methods
            // a) A class whose definition is split across multiple files using the 'partial' keyword.
            // b) Better organization, teamwork on the same class, and separating generated code from hand-written code.
            // c) A method declared in one part of a partial class and (optionally) implemented in another; returns void.
            // d) The compiler removes the declaration and all calls to it; no error occurs.
            #endregion

            #endregion

            #region Part 2 - Practical

            DeliveryUtilities.PrintSystemTitle();

            // Calling a static member triggers the static constructor automatically (never called manually).
            Console.WriteLine($"Shipments before creation : {Shipment.GetTotalShipmentsCreated()}");

            // ---------- Creating shipments ----------
            DeliveryUtilities.PrintSection("Creating Shipments...");

            Driver driver = new Driver(1, "Ahmed Mohamed", "01012345678");
            DeliveryCenter center = new DeliveryCenter("Cairo Delivery Center");
            center.Driver = driver;

            StandardShipment standard = new StandardShipment("SH001", "Laptop", 3, 80,
                new DeliveryAddress("Cairo", "Taha Hussein", 3));
            Console.WriteLine("Standard Shipment Created");
            ExpressShipment express = new ExpressShipment("SH002", "Mobile Phone", 2, 60,
                new DeliveryAddress("Giza", "Pyramids St", 12), 30);
            Console.WriteLine("Express Shipment Created");
            InternationalShipment international = new InternationalShipment("SH003", "Television", 8, 120,
                new DeliveryAddress("Alexandria", "Corniche", 7), 100, "Germany");
            Console.WriteLine("International Shipment Created");

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            DeliveryUtilities.PrintSection("Object Copying");

            Shipment shipment1 = standard;
            Shipment shipment2 = shipment1;   
            Console.WriteLine($"Original Shipment : {shipment1.trackingCode}");
            Console.WriteLine($"Assigned Shipment : {shipment2.trackingCode}");
            Console.WriteLine($"Same Object : {ReferenceEquals(shipment1, shipment2)}");

            Shipment actualCopy = shipment1.CopyShipment();
            Console.WriteLine($"CopyShipment() Same Object : {ReferenceEquals(shipment1, actualCopy)}");

            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine("Shallow Copy");
            DeliveryUtilities.PrintSeparator('-');
            Shipment shallow = standard.ShallowCopy();
            Console.WriteLine($"Different Shipment Objects : {!ReferenceEquals(standard, shallow)}");
            Console.WriteLine($"Original Shipment Address : {standard.destination.City}");
            Console.WriteLine($"Copied Shipment Address : {shallow.destination.City}");
            Console.WriteLine("Changing copied shipment address...");
            shallow.destination.City = "Giza";
            Console.WriteLine($"Original Shipment Address : {standard.destination.City}");
            Console.WriteLine($"Copied Shipment Address : {shallow.destination.City}");
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(standard.destination, shallow.destination)}");

            standard.destination.City = "Cairo";


            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine("Deep Copy");
            DeliveryUtilities.PrintSeparator('-');
            Shipment deep = standard.DeepCopy();
            Console.WriteLine($"Original Shipment Address : {standard.destination.City}");
            Console.WriteLine($"Copied Shipment Address : {deep.destination.City}");
            Console.WriteLine("Changing copied shipment address...");
            deep.destination.City = "Giza";
            Console.WriteLine($"Original Shipment Address : {standard.destination.City}");
            Console.WriteLine($"Copied Shipment Address : {deep.destination.City}");
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(standard.destination, deep.destination)}");

            DeliveryUtilities.PrintSection("Extension Methods");
            Console.WriteLine(standard.GetSummary());
            Console.WriteLine(express.GetSummary());
            Console.WriteLine(international.GetSummary());
            Console.WriteLine();
            Console.WriteLine($"{standard.trackingCode} Is Delivered : {standard.IsDelivered()}");
            Console.WriteLine($"{international.trackingCode} Is Delivered : {international.IsDelivered()}");

            DeliveryUtilities.PrintSection("Tracking Status");
            center.PrintTrackingStatuses();
            standard.UpdateTrackingStatus("Out For Delivery");

            DeliveryUtilities.PrintSection("Static Utilities");
            center.PrintAllShipments();
            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");

            DeliveryUtilities.PrintSection("Insurance");
            DeliveryReport.PrintInsurance(standard);
            DeliveryReport.PrintInsurance(express);
            DeliveryReport.PrintInsurance(international);

            DeliveryUtilities.PrintSection("Printing Using ITrackable[]...");
            ITrackable[] trackables = { standard, express, international };
            foreach (ITrackable t in trackables)
                DeliveryReport.PrintShipment(t);

            DeliveryUtilities.PrintSection("Printing Using IInsurable[]...");
            IInsurable[] insurables = { standard, express, international };
            foreach (IInsurable i in insurables)
                DeliveryReport.PrintInsurance(i);
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");

            DeliveryUtilities.PrintSection("Printing Using DeliveryHelper...");
            DeliveryHelper.PrintShipmentDetails(standard);
            DeliveryHelper.PrintShipmentDetails(express);
            DeliveryHelper.PrintShipmentDetails(international);

            DeliveryUtilities.PrintSection("Updating Weight...");
            Console.WriteLine($"Original Weight : {standard.weight} KG");
            standard.UpdateWeight(5);
            Console.WriteLine($"Updated Weight : {standard.weight} KG");
            standard.UpdateWeight(5, 0.5m);
            Console.WriteLine($"Updated Weight After Packing : {standard.weight} KG");

            DeliveryUtilities.PrintSection("Printing Using Shipment[]...");
            Shipment[] shipments = { standard, express, international };
            foreach (Shipment s in shipments)
                s.PrintShipment();

            DeliveryUtilities.PrintSection("Sealed Class / Sealed Method Demo...");
            CompletedShipment completed = new CompletedShipment("SH004", "Keyboard", 1, 40,
                new DeliveryAddress("Cairo", "Nasr City", 5));
            completed.PrintShipment();

            PriorityInternationalShipment priority = new PriorityInternationalShipment("SH005", "Camera", 2, 150,
                new DeliveryAddress("Cairo", "Zamalek", 9), 60, "France");
            Console.WriteLine(priority.GenerateCustomsReport());

            // ---------- Partial method ----------
            // Declaration is in Shipment.Tracking.cs, implementation in Shipment.cs - same Shipment class.
            DeliveryUtilities.PrintSection("Partial Method");
            standard.UpdateTrackingStatus("Delivered");

            DeliveryUtilities.PrintSection("Assignment Completed");

            #endregion
        }
    }

    #region Interfaces, Models and Shipment types
    public class DeliveryAddress
    {
        public string City;
        public string Street;
        public int BuildingNumber;
        public DeliveryAddress(string City, string Street, int BuildingNumber)
        {
            this.City = City;
            this.Street = Street;
            this.BuildingNumber = BuildingNumber;
        }
        public string GetFullAddress()
        {
            return $"{City},{Street},{BuildingNumber}";
        }
    }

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

    public class StandardShipment : Shipment
    {
        public StandardShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination) :
            base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {
            trackingStatus = "In Transit";
        }

        public override string Title { get { return "Standard Shipment"; } }
        public override decimal EstimatedCost { get { return DeliveryFee + (Weight * 5); } }
        public override void PrintShipment()
        {
            Console.WriteLine(BasicInfo() + "\n" + CostLine());
        }
        public override decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
    }

    public class ExpressShipment : Shipment
    {
        private decimal ExtraFee;
        public ExpressShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination, decimal ExtraFee) :
            base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {
            this.extraFee = ExtraFee;
            trackingStatus = "Out For Delivery";
        }
        public decimal extraFee
        {
            get { return ExtraFee; }
            set
            {
                if (value >= 0)
                    ExtraFee = value;
            }
        }
        public override string Title { get { return "Express Shipment"; } }
        public override decimal EstimatedCost { get { return DeliveryFee + (Weight * 5) + ExtraFee; } }
        public override void PrintShipment()
        {
            Console.WriteLine(BasicInfo() + $"\nExtra Fee : {ExtraFee} EGP\n" + CostLine());
        }
        public override decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
    }

    public class InternationalShipment : Shipment
    {
        private string DestinationCountry = "Unknown";
        private decimal CustomsFee;

        public string destinationCountry
        {
            get { return DestinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    DestinationCountry = value;
            }
        }
        public decimal customsFee
        {
            get { return CustomsFee; }
            set
            {
                if (value >= 0)
                    CustomsFee = value;
            }
        }
        public InternationalShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination,
            decimal CustomsFee, string DestinationCountry) :
            base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {
            this.destinationCountry = DestinationCountry;
            this.customsFee = CustomsFee;
            trackingStatus = "Delivered";
        }
        public override string Title { get { return "International Shipment"; } }
        public override decimal EstimatedCost { get { return DeliveryFee + (Weight * 5) + CustomsFee; } }
        public override void PrintShipment()
        {
            Console.WriteLine(BasicInfo() + $"\nDestination Country : {DestinationCountry}\nCustoms Fee : {CustomsFee} EGP\n" + CostLine());
        }
        public override decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }

        public virtual string GenerateCustomsReport()
        {
            return $"Customs Report: {trackingCode} to {DestinationCountry}, customs fee {CustomsFee} EGP.";
        }
    }

    public class PriorityInternationalShipment : InternationalShipment
    {
        public PriorityInternationalShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination,
            decimal CustomsFee, string DestinationCountry) :
            base(TrackingCode, Description, Weight, DeliveryFee, Destination, CustomsFee, DestinationCountry)
        {
        }
        public override string Title { get { return "Priority International Shipment"; } }

        public sealed override string GenerateCustomsReport()
        {
            return $"PRIORITY Customs Report: {trackingCode} to {destinationCountry}, customs fee {customsFee} EGP (fast-track).";
        }
    }

    public sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination) :
            base(TrackingCode, Description, Weight, DeliveryFee, Destination)
        {
            trackingStatus = "Delivered";
        }
        public override string Title { get { return "Completed Shipment"; } }
        public override decimal EstimatedCost { get { return DeliveryFee + (Weight * 5); } }
        public override void PrintShipment()
        {
            Console.WriteLine(BasicInfo() + "\n" + CostLine() + "\nStatus : Delivered");
        }
        public override decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
    }
    #endregion

    #region Partial class Shipment - part 1 (main members)
    // Main part of the partial class: properties, constructors, cost, printing, copying, static members.
    public abstract partial class Shipment : ITrackable, IInsurable
    {
        // ---- Static members (Q4, Q5, Q6) ----
        private static int TotalShipmentsCreated;

        // Static constructor: runs automatically once, before first use of Shipment. Never called manually.
        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }

        // ---- Instance members (Assignment 04) ----
        private string TrackingCode = "UNKNOWN";
        private string Description = "Unknown";
        protected decimal Weight = 1;
        protected decimal DeliveryFee = 50;
        private DeliveryAddress Destination;

        public string trackingCode
        {
            get { return TrackingCode; }
            init
            {
                if (!string.IsNullOrWhiteSpace(value))
                    TrackingCode = value;
            }
        }
        public string description
        {
            get { return Description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    Description = value;
            }
        }
        public decimal weight
        {
            get { return Weight; }
            set
            {
                if (value > 0)
                    Weight = value;
            }
        }
        public decimal deliveryFee
        {
            get { return DeliveryFee; }
            private set
            {
                if (value > 0)
                    DeliveryFee = value;
            }
        }
        public DeliveryAddress destination
        {
            get { return Destination; }
            set { Destination = value; }
        }

        public abstract decimal EstimatedCost { get; }
        public abstract void PrintShipment();
        public abstract decimal CalculateInsurance();

        public virtual string Title
        {
            get { return "Shipment"; }
        }

        protected Shipment(string TrackingCode)
        {
            this.trackingCode = TrackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress("Cairo", "Taha Hussein", 3);
            TotalShipmentsCreated++;
        }

        protected Shipment(string TrackingCode, string Description, decimal Weight, decimal DeliveryFee, DeliveryAddress Destination)
        {
            this.trackingCode = TrackingCode;
            this.description = Description;
            this.weight = Weight;
            this.deliveryFee = DeliveryFee;
            this.Destination = Destination;
            TotalShipmentsCreated++;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
        }
        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if (newWeight > 0 && extraPackingWeight >= 0)
                Weight = newWeight + extraPackingWeight;
        }

        protected string BasicInfo()
        {
            return $"{Title}\nTracking Code : {TrackingCode}\nDescription : {Description}\n" +
                   $"Weight : {Weight} KG\nDelivery Fee : {DeliveryFee} EGP";
        }
        protected string CostLine()
        {
            return $"Estimated Cost : {EstimatedCost} EGP";
        }

        // ---- Object copying (Q1, Q2, Q3) ----

        // Shallow copy: new Shipment, but the DeliveryAddress object is SHARED with the original.
        public Shipment ShallowCopy()
        {
            return (Shipment)MemberwiseClone();
        }

        // Deep copy: new Shipment AND a new DeliveryAddress.
        public Shipment DeepCopy()
        {
            Shipment copy = (Shipment)MemberwiseClone();
            copy.Destination = new DeliveryAddress(Destination.City, Destination.Street, Destination.BuildingNumber);
            return copy;
        }

        // General copy method: returns an independent copy (deep).
        public Shipment CopyShipment()
        {
            return DeepCopy();
        }

        // Partial method implementation (declared in Shipment.Tracking.cs).
        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }
    }
    #endregion

    #region Partial class Shipment - part 2 (tracking members)
    // Tracking part of the partial class.
    public abstract partial class Shipment
    {
        protected string trackingStatus = "Pending";

        public string TrackingStatus
        {
            get { return trackingStatus; }
        }

        public virtual string GetTrackingStatus()
        {
            return $"Shipment {trackingCode} is {trackingStatus}.";
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
                return;

            trackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }

        // Partial method declaration (implemented in Shipment.cs).
        partial void OnTrackingStatusChanged(string newStatus);
    }
    #endregion

    #region Static classes and DeliveryCenter
    // Q7: static class - cannot be instantiated, contains only static members.
    public static class DeliveryUtilities
    {
        public static void PrintSeparator(char ch = '=')
        {
            Console.WriteLine(new string(ch, 42));
        }

        public static void PrintSystemTitle()
        {
            PrintSeparator();
            Console.WriteLine("Smart Delivery Management System");
            PrintSeparator();
        }

        public static void PrintSection(string title)
        {
            PrintSeparator();
            Console.WriteLine(title);
            PrintSeparator();
        }
    }

    // Q8: extension methods (static class, static methods, 'this' on first parameter).
    public static class ShipmentExtensions
    {
        public static string GetSummary(this Shipment shipment)
        {
            string type = shipment.Title.Replace(" Shipment", "");
            return $"{shipment.trackingCode} | {type} | {shipment.weight} KG | {shipment.TrackingStatus}";
        }

        public static bool IsDelivered(this Shipment shipment)
        {
            return shipment.TrackingStatus == "Delivered";
        }
    }

    public static class DeliveryReport
    {
        public static void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }

        public static void PrintInsurance(IInsurable shipment)
        {
            string name = shipment is Shipment s ? s.Title : "Shipment";
            Console.WriteLine($"{name} Insurance : {shipment.CalculateInsurance():F2} EGP");
        }
    }

    public static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            shipment.PrintShipment();
            Console.WriteLine($"{shipment.Title} Printed Successfully.");
        }
    }

    public class DeliveryCenter
    {
        public int size = 20;
        public string CenterName;
        private Shipment?[] shipments;

        public Driver? Driver { get; set; }

        public DeliveryCenter(string CenterName)
        {
            this.CenterName = CenterName;
            shipments = new Shipment?[size];
        }

        public Shipment? this[int index]
        {
            get
            {
                if (shipments != null && index < shipments.Length && index >= 0)
                    return shipments[index];
                return null;
            }
            set
            {
                if (shipments != null && index < shipments.Length && index >= 0)
                    shipments[index] = value;
            }
        }

        public Shipment? this[string TrackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i] != null && TrackingCode == shipments[i]!.trackingCode)
                        return shipments[i];
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipments == null)
                return false;
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string TrackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null && shipments[i]!.trackingCode == TrackingCode)
                {
                    shipments[i] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine("Delivery Center");
            DeliveryUtilities.PrintSeparator('-');
            Console.WriteLine($"Driver : {(Driver != null ? Driver.FullName : "Not assigned")}");

            bool any = false;
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    DeliveryUtilities.PrintSeparator('-');
                    shipments[i]!.PrintShipment();
                    any = true;
                }
            }
            if (!any)
                Console.WriteLine("(no shipments)");
        }

        public void PrintTrackingStatuses()
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    ITrackable trackable = shipments[i]!;
                    DeliveryReport.PrintShipment(trackable);
                }
            }
        }
    }
    #endregion
}