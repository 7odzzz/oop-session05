using Lec_5_Oop_Assigment.HelperMethods;
using Lec_5_Oop_Assigment.Shipments;

namespace Lec_5_Oop_Assigment
{
    internal class Program
    {

       

       static void Main(string[] args)
       {


            #region Part 01 - Theoretical Questions

            #region Q1 - Object Copying

            // a) Object variable assignment copies the reference of the object,
            //    so both variables point to the same object in memory.

            // b) No, assigning one object variable to another does not create
            //    a new object. It only copies the reference.

            // c) Copying an object creates a new object with the same data
            //    but a different reference.
            //    Copying a reference means both variables point to the same object.

            #endregion

            #region Q2 - Shallow Copy vs Deep Copy

            // a) Shallow Copy: Creates a new object and copies its data,
            //    but reference-type members share the same referenced objects.

            // b) Deep Copy: Creates a new object and independent copies
            //    of its reference-type members.

            // c) In Shallow Copy, reference-type members are copied as references,
            //    so both objects share the same nested objects.

            // d) In Deep Copy, new independent objects are created
            //    for reference-type members.

            // e) Deep Copy is safer when copying a Shipment that contains
            //    a DeliveryAddress, because modifying the copied address
            //    will not affect the original shipment.

            #endregion

            #region Q3 - Static Members

            // a) Static Field: Belongs to the class itself and is shared
            //    among all objects.
            //    Instance Field: Belongs to a specific object, and each object
            //    has its own copy.

            // b) Static Method: Belongs to the class rather than an object.
            //    No, a static method cannot directly access instance members
            //    because they belong to specific objects.

            // c) Static Constructor: Initializes static members.
            //    It executes automatically once before the class is first used
            //    and cannot be called manually.

            // d) Static Class: A class that contains only static members.
            //    No, we cannot create an object from a static class.

            #endregion

            #region Q4 - Extension Methods

            // a) Extension Method: Allows us to add new methods to an existing
            //    class without modifying its original code or creating a derived class.

            // b) The 'this' keyword must be used in the first parameter.

            // c) An Extension Method must be declared inside a non-nested,
            //    non-generic static class, and the method itself must be static.

            // d) No, an Extension Method cannot directly access private members
            //    of the class it extends. It can access members available to it.

            #endregion

            #region Q5 - Partial Classes and Partial Methods

            // a) Partial Class: Allows us to split one class into multiple files
            //    using the 'partial' keyword. All parts are combined into one class
            //    during compilation.

            // b) To organize code, improve readability, and make large classes
            //    easier to maintain.

            // c) Partial Method: Allows us to declare a method in one part
            //    of a partial class and implement it in another part
            //    of the same class.

            // d) If a traditional optional partial method (partial void)
            //    has no implementation, the compiler removes its declaration
            //    and calls during compilation.

            #endregion

            #endregion




            #region Paet 02 - Practical Questions
           
            #region Logic Test 
            //Shipment shipment = new StandardShipment("H2-K9", "LapTop", 45m, 95.2m, new DeliveryAddress(), "Pending");
            //Shipment shipment01 = new ExpressShipment("H2-K9", "LapTop", 45m, 95.2m, new DeliveryAddress(),50m,"IN Transit");


            //Console.WriteLine( shipment.GetTrackingStatus(shipment)) ;
            //Console.WriteLine( shipment01.GetTrackingStatus(shipment01)) ;

            //shipment.UpdateTrackingStatus(shipment, "Delivered");
            //shipment.UpdateTrackingStatus(shipment01, "On wait");
            //shipment.UpdateTrackingStatus(null, "On wait"); // validation works 
            #endregion

            #region 5,6,7 Shipment Counter , Static CTOR , Calling GetTotalShipmentsCreated() 

            // Static Ctor Works in the first usage of the class
            //Shipment shipment01 = new StandardShipment("H2-K9", "LapTop", 45m, 95.2m, new DeliveryAddress(), "Pending");

            // Shipment shipment02 = new ExpressShipment("H2-K9", "LapTop", 45m, 95.2m, new DeliveryAddress(), 50m, "IN Transit");
            // Shipment shipment03 = new StandardShipment("H2-K9", "LapTop", 45m, 95.2m, new DeliveryAddress(), "Pending");
            // Shipment shipment04 = new ExpressShipment("H2-K9", "LapTop", 45m, 95.2m, new DeliveryAddress(), 50m, "IN Transit");
            // Shipment shipment05 = new StandardShipment("H2-K9", "LapTop", 45m, 95.2m, new DeliveryAddress(), "Pending");
            // Shipment shipment06 = new ExpressShipment("H2-K9", "LapTop", 45m, 95.2m, new DeliveryAddress(), 50m, "IN Transit");
            // Shipment shipment07 = new StandardShipment("H2-K9", "LapTop", 45m, 95.2m, new DeliveryAddress(), "Pending");
            // Shipment shipment08 = new ExpressShipment("H2-K9", "LapTop", 45m, 95.2m, new DeliveryAddress(), 50m, "IN Transit");


            //Console.WriteLine($"With Calling the Variable: {Shipment.TotalShipmentsCreated}" );
            //Console.WriteLine($"With Calling the method:   {Shipment.GetTotalShipmentsCreated()}");
            #endregion
          
            
            //Shipment standardShipment = new StandardShipment("H2-K9", "LapTop", 45m, 95.2m,  deliveryAddress);
           
            DeliveryAddress deliveryAddress = new DeliveryAddress(42, "Cairo", "Fifth SettleMent");
            DeliveryCenter deliveryCenter = new DeliveryCenter("Cairo");

            Console.WriteLine( $"Total shipments: {Shipment.TotalShipmentsCreated}" );


            StandardShipment standardShipment = Helper.ReadStandardShipment();
            ExpressShipment expressShipment = Helper.ReadExpressShipment();
            InterNationalShipment interNationalShipment = Helper.ReadInterNationalShipment();



            #region Creating Shipments
            Console.WriteLine("\n====================");
            Console.WriteLine("Creating Shipments....");
            Console.WriteLine("====================\n");
            Console.WriteLine($"[ {standardShipment.GetType().Name} ] Created");
            Console.WriteLine($"[ {expressShipment.GetType().Name}  ] Created");
            Console.WriteLine($"[ {interNationalShipment.GetType().Name}  ] Created");

            #endregion

            Console.WriteLine($"Total Shipments Created: {Shipment.TotalShipmentsCreated} \n");

            #region 1,2 Refernce assigment

            Console.WriteLine("=============================");
            Console.WriteLine("Object Copying");
            Console.WriteLine("=============================\n");

             
            Shipment refShipment = standardShipment.CopyShipment(standardShipment);

            Console.WriteLine($"Original Shipment: {standardShipment.TrackingCode}");
            Console.WriteLine($"Assigned Shipment: {refShipment.TrackingCode}");
        
            Console.WriteLine($"Same Obj: {standardShipment.GetHashCode().Equals(refShipment.GetHashCode())}"); // True


            //Console.WriteLine(shipment.Destination.City); // cairo
            //Console.WriteLine(shipment01.Destination.City); // cairo

            //shipment.Destination.City = "Giza";
            //Console.WriteLine(shipment.Destination.City); // Giza
            //Console.WriteLine(shipment01.Destination.City); // Giza




            // both refering for the same obj any change will occur for the other

            #endregion

            #region 3,4 Shallow ,Deep Copy

            Console.WriteLine("\n--------------------------");
            Console.WriteLine("Shallow Copy");
            Console.WriteLine("--------------------------");

            //Shipment shipment = new StandardShipment("H2-K9", "LapTop", 45m, 95.2m, deliveryAddress, "Pending");

            Shipment shallowCopyShipment = standardShipment.ShallowCopy(); // Shallow copy the caller [shipment]


            //shipment01.Weight = 12m;
            //Console.WriteLine(shipment.Weight); // 45
            //Console.WriteLine(shipment01.Weight); // 12

            Console.WriteLine($"Original Shipment Address: {shallowCopyShipment.Destination.City}"); // same
            Console.WriteLine($"Assigned Shipment Address: {standardShipment.Destination.City} \n" ); // same


            Console.WriteLine("Changing copied shipment address... \n");
            shallowCopyShipment.Destination.City = "Giza";

            //// Shares the same Address
            Console.WriteLine($"Original Shipment Address: {shallowCopyShipment.Destination.City}");
            Console.WriteLine($"Assigned Shipment Address: {standardShipment.Destination.City} \n");

            Console.WriteLine($"Same DeliveryAddress Obj: {standardShipment.GetHashCode().Equals(shallowCopyShipment.GetHashCode())}");




            // ---- Deep Copy -----

            Console.WriteLine("\n--------------------------");
            Console.WriteLine("Deep Copy");
            Console.WriteLine("----------------------------");

            Shipment deepCopyShipment = standardShipment.DeepCopy(); // standardShipment City Was Giza because it's assigned above after editing

            Console.WriteLine($"Original Shipment Address: {standardShipment.Destination.City}"); // same
            Console.WriteLine($"Assigned Shipment Address: {deepCopyShipment.Destination.City} "); // same


            Console.WriteLine("\nChanging copied shipment address... \n");
            deepCopyShipment.Destination.City = "Zamalek";

            // Shares diffren Address
            Console.WriteLine($"Original Shipment Address: {standardShipment.Destination.City}"); 
            Console.WriteLine($"Assigned Shipment Address: {deepCopyShipment.Destination.City} \n"); 
            Console.WriteLine($"Same DeliveryAddress Obj: {standardShipment.GetHashCode().Equals(deepCopyShipment.GetHashCode())}");




            #endregion
            
            #region 5. Extensions Methods Part
            Console.WriteLine("\n============================");
            Console.WriteLine("Extension Methods");
            Console.WriteLine("============================");

            Console.WriteLine( standardShipment.GetSummary());
            Console.WriteLine( expressShipment.GetSummary() );
            Console.WriteLine( interNationalShipment.GetSummary());

            Console.WriteLine( $"{standardShipment.TrackingCode} Is Delivered: {standardShipment.IsDelivered()}") ;
            Console.WriteLine( $"{expressShipment.TrackingCode} Is Delivered: {expressShipment.IsDelivered()}") ;
            Console.WriteLine( $"{interNationalShipment.TrackingCode} Is Delivered: {interNationalShipment.IsDelivered()}");






            #endregion

            #region 6. Tracking Status
            Console.WriteLine("\n=========================");
            Console.WriteLine("Tracking Status");
            Console.WriteLine("=========================\n");

            standardShipment.UpdateTrackingStatus(standardShipment, "Out For Delivery ");
            expressShipment.UpdateTrackingStatus(expressShipment, "About To Arrive");
            interNationalShipment.UpdateTrackingStatus(interNationalShipment, "Delivered");

            #endregion

            #region Static Utilities , Delivery Center

            Console.WriteLine("\n============================");
            Console.WriteLine("Static Utilities");
            Console.WriteLine("============================\n\n");


            Console.WriteLine("---------------------------");
            Console.WriteLine($"Delivery Center [ {deliveryCenter.CenterName} ]");
            Console.WriteLine("---------------------------\n");


            Console.WriteLine($"Total Shipments Created: {Shipment.TotalShipmentsCreated}");
            Console.WriteLine("\n============================");

            #endregion

            #region Partial Method Part

            Console.WriteLine("\n===============================");
            Console.WriteLine("Partial Method");
            Console.WriteLine("===============================\n");

            standardShipment.UpdateTrackingStatus(standardShipment, "Delivered");

            #endregion

            #region Printing All Shipments

            deliveryCenter.AddShipment(standardShipment);
            deliveryCenter.AddShipment(expressShipment);
            deliveryCenter.AddShipment(interNationalShipment);
            deliveryCenter.PrintAllShipments(); 
            #endregion


            Console.WriteLine("=========================================");
            Console.WriteLine("Assigment Completed");
            Console.WriteLine("=========================================");


            #endregion




        }
    }
}
