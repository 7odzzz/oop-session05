//using Lec_5_Oop_Assigment.Shipments;

//namespace Lec_5_Oop_Assigment
//{
//    internal class Program
//    {
//        static void Main(string[] args)
//        {









//            #region Practical Question

//            #region Test Logic
//            // a) is done (ObjectCopy)
//            //DeliveryAddress deliveryAddress = new DeliveryAddress(0, "Cairo", "Tahrir");
//            //Shipment shipment = new ExpressShipment("SH22","laptop",3m,50m, deliveryAddress,90m);


//            //Shipment shipment01 = shipment.CopyShipment(shipment); // receive the returend copied obj 

//            //shipment01.Description = "Ipad"; // haso bb3d
//            //shipment01.Weight = 45m;
//            //shipment01 = null!;

//            //shipment.PrintShipment();



//            //shipment01.PrintShipment();


//            ////b) (Shallow Copy)
//            //Shipment shipment = new ExpressShipment("SH22", "laptop", 3m, 50m, deliveryAddress, 90m);
//            //Shipment shipment01 = shipment.ShallowCopy(); // diffrent object At heap

//            //shipment01.Weight = 832m;
//            //shipment01.Description = " HP-934#xdd";
//            //shipment01.Destination.City = "Giza"; // Both Affected cause Shallow copying points to same nested refrences

//            //shipment.PrintShipment(); // kol wahed has it's own data  
//            //shipment01.PrintShipment();


//            //c) (DeepCopy)

//            //Shipment shipment = new ExpressShipment("SH22", "laptop", 3m, 50m, deliveryAddress, 90m);
//            //Shipment shipment01 = shipment.DeepCopy(); // diffrent object At heap

//            //Console.WriteLine("Before Change");
//            //shipment.PrintShipment(); // kol wahed has it's own data  
//            //shipment01.PrintShipment();

//            //shipment01.Weight = 832m;
//            //shipment01.Description = " HP-934#xdd";
//            //shipment01.Destination.City = "Giza"; // Both has diffrent obj of Destination
//            //shipment01.Destination.BuildingNumber = 35; // Both has diffrent obj of Destination

//            //Console.WriteLine("=======================================");
//            //Console.WriteLine("After Change: ");
//            //shipment.PrintShipment(); // kol wahed has it's own data  
//            //shipment01.PrintShipment();

//            //Console.WriteLine(shipment.GetHashCode() .Equals (shipment01.GetHashCode())); // False Diffrent hashcodes


//            // d,e)Static Field Test
//            //Shipment shipment = new ExpressShipment("SH22", "laptop", 3m, 50m, deliveryAddress, 90m);
//            //Shipment shipment01 = new InterNationalShipment("Sw332", "laptop", 3m, 50m, deliveryAddress, "Germany" , 58m);
//            //Shipment shipment02 = new StandardShipment("deH22", "mobile", 3m, 50m, deliveryAddress);
//            //Shipment shipment03 = new ExpressShipment("5mfrk");

//            //Console.WriteLine(Shipment.TotalShipmentsCreated); //4


//            //Console.WriteLine($"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}" );
//            //DeliveryCenter deliveryCenter = new DeliveryCenter("Cairo");

//            //DeliveryUtilities.PrintSystemTitle(deliveryCenter);

//            // 8) Extension
//            //Shipment shipment = new ExpressShipment("SH22", "laptop", 3m, 50m, deliveryAddress, 90m);
//            //Shipment shipment01 = new InterNationalShipment("Sw332", "laptop", 3m, 50m, deliveryAddress, "Germany", 58m);
//            //Console.WriteLine( ShipmentExtensions.GetSummary(shipment) );
//            //Console.WriteLine( ShipmentExtensions.GetSummary(shipment01) );

//            //Console.WriteLine( ShipmentExtensions.IsDelivered(shipment) ); //false
//            //Console.WriteLine( ShipmentExtensions.IsDelivered(shipment01) ); //true

//            //9,10)

//            //Shipment shipment = new StandardShipment("deH22", "mobile", 3m, 50m, deliveryAddress,"in transit");
//            //Console.WriteLine( shipment.GetTrackingStatus() );
//            //shipment.UpdateTrackingStatus();
//            #endregion


//            #region implement main
//            DeliveryAddress deliveryAddress = new DeliveryAddress(0, "Cairo", "Tahrir");

//            // a)
//            //Shipment shipment = new ExpressShipment("SH22", "laptop", 3m, 50m, deliveryAddress, 90m,"IN Transit");


//            //Shipment shipment01 = shipment.CopyShipment(shipment); // receive the returend copied obj 

//            //shipment01.Description = "Ipad"; // haso bb3d
//            //shipment01.Weight = 45m;
//            //shipment01 = null!;

//            //shipment.PrintShipment();
//            //shipment01.PrintShipment();


//            //b) (Shallow Copy)
//            //Shipment shipment = new ExpressShipment("SH22", "laptop", 3m, 50m, deliveryAddress, 90m,"Pending");
//            //Shipment shipment01 = shipment.ShallowCopy(); // diffrent object At heap

//            //shipment01.Weight = 832m;
//            //shipment01.Description = " HP-934#xdd";
//            //shipment01.Destination.City = "Giza"; // Both Affected cause Shallow copying points to same nested refrences

//            //shipment.PrintShipment(); // kol wahed has it's own data  
//            //shipment01.PrintShipment();



//            // c) Deep Copy 
//            Shipment shipment = new ExpressShipment("SH22", "laptop", 3m, 50m, deliveryAddress, 90m);
//            Shipment shipment01 = shipment.DeepCopy(); // diffrent object At heap

//            Console.WriteLine("Before Change");
//            shipment.PrintShipment(); // kol wahed has it's own data  
//            shipment01.PrintShipment();

//            shipment01.Weight = 832m;
//            shipment01.Description = " HP-934#xdd";
//            shipment01.Destination.City = "Giza"; // Both has diffrent obj of Destination
//            shipment01.Destination.BuildingNumber = 35; // Both has diffrent obj of Destination

//            Console.WriteLine("=======================================");
//            Console.WriteLine("After Change: ");
//            shipment.PrintShipment(); // kol wahed has it's own data  
//            shipment01.PrintShipment();

//            Console.WriteLine(shipment.GetHashCode().Equals(shipment01.GetHashCode())); // False Diffrent hashcodes



//            #endregion





//            #endregion
//        }
//    }
//}


using Lec_5_Oop_Assigment.Shipments;

namespace Lec_5_Oop_Assigment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region System Title

            Console.WriteLine("==========================================");
            Console.WriteLine("Smart Delivery Management System");
            Console.WriteLine("==========================================");

            // Trigger the static constructor before creating shipments
            Shipment.GetTotalShipmentsCreated();

            #endregion


            #region Creating Shipments

            Console.WriteLine("\nCreating Shipments...\n");

            DeliveryAddress deliveryAddress =
                new DeliveryAddress(0, "Cairo", "Tahrir");

            Shipment shipment = new StandardShipment(
                "SH001", "Standard", 3m, 50m, deliveryAddress,"PEnding");

            Shipment shipment01 = new ExpressShipment(
                "SH002", "Express", 2m, 50m, deliveryAddress, 90m,"IN TRansit");

            Shipment shipment02 = new InterNationalShipment(
                "SH003", "International", 8m, 50m,
                deliveryAddress, "Germany", 58m,"Delivered");

            // Set tracking statuses
            shipment.TrackingStatus = "In Transit";
            shipment01.TrackingStatus = "Out For Delivery";
            shipment02.TrackingStatus = "Delivered";

            Console.WriteLine("\nTotal Shipments Created : " +
                Shipment.GetTotalShipmentsCreated());

            #endregion


            #region Object Copying

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Object Copying");
            Console.WriteLine("==========================================");

            // A) Reference Assignment

            Shipment shipment03 = shipment;

            Console.WriteLine($"\nOriginal Shipment  : {shipment.TrackingCode}");
            Console.WriteLine($"Assigned Shipment  : {shipment03.TrackingCode}");

            Console.WriteLine("\nSame Object : " +
                ReferenceEquals(shipment, shipment03));


            // B) Shallow Copy

            Console.WriteLine("\n------------------------------------------");
            Console.WriteLine("Shallow Copy");
            Console.WriteLine("------------------------------------------");

            Shipment shipment04 = shipment.ShallowCopy();

            Console.WriteLine("\nOriginal Shipment Address : " +
                shipment.Destination.City);

            Console.WriteLine("Copied Shipment Address   : " +
                shipment04.Destination.City);

            Console.WriteLine("\nChanging copied shipment address...");

            shipment04.Destination.City = "Giza";

            Console.WriteLine("\nOriginal Shipment Address : " +
                shipment.Destination.City);

            Console.WriteLine("Copied Shipment Address   : " +
                shipment04.Destination.City);

            Console.WriteLine("\nSame DeliveryAddress Object : " +
                ReferenceEquals(shipment.Destination, shipment04.Destination));


            // C) Deep Copy

            Console.WriteLine("\n------------------------------------------");
            Console.WriteLine("Deep Copy");
            Console.WriteLine("------------------------------------------");

            // Restore original address
            shipment.Destination.City = "Cairo";

            Shipment shipment05 = shipment.DeepCopy();

            Console.WriteLine("\nOriginal Shipment Address : " +
                shipment.Destination.City);

            Console.WriteLine("Copied Shipment Address   : " +
                shipment05.Destination.City);

            Console.WriteLine("\nChanging copied shipment address...");

            shipment05.Destination.City = "Giza";

            Console.WriteLine("\nOriginal Shipment Address : " +
                shipment.Destination.City);

            Console.WriteLine("Copied Shipment Address   : " +
                shipment05.Destination.City);

            Console.WriteLine("\nSame DeliveryAddress Object : " +
                ReferenceEquals(shipment.Destination, shipment05.Destination));

            #endregion


            #region Extension Methods

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Extension Methods");
            Console.WriteLine("==========================================\n");

            Console.WriteLine(ShipmentExtensions.GetSummary(shipment));

            Console.WriteLine(ShipmentExtensions.GetSummary(shipment01));

            Console.WriteLine(ShipmentExtensions.GetSummary(shipment02));

            Console.WriteLine("\n");

            Console.WriteLine("SH001 Is Delivered : " +
                ShipmentExtensions.IsDelivered(shipment));

            Console.WriteLine("SH003 Is Delivered : " +
                ShipmentExtensions.IsDelivered(shipment02));

            #endregion


            #region Tracking Status

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Tracking Status");
            Console.WriteLine("==========================================\n");

            Console.WriteLine(shipment.GetTrackingStatus());

            shipment.UpdateTrackingStatus("Out For Delivery");

            #endregion


            #region Static Utilities

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Static Utilities");
            Console.WriteLine("==========================================");

            DeliveryCenter deliveryCenter =
                new DeliveryCenter("Cairo");

            DeliveryUtilities.PrintSystemTitle(deliveryCenter);

            Console.WriteLine("\nTotal Shipments Created : " +
                Shipment.GetTotalShipmentsCreated());

            #endregion


            #region Partial Method

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Partial Method");
            Console.WriteLine("==========================================\n");

            shipment.UpdateTrackingStatus("Delivered");

            #endregion


            Console.WriteLine("\n==========================================");
            Console.WriteLine("Assignment Completed");
            Console.WriteLine("==========================================");
        }
    }
}
