using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Numerics;
using System.Text;
using System.Threading.Channels;
using System.Timers;
using static System.Net.WebRequestMethods;

namespace Lec_5_Oop_Assigment.Shipments
{
      // Partial clas
        // 1. Use the partial keyword in every part of the class.
        // 2. All parts must have the same class name.
        // 3. All parts must be in the same namespace.
        // 4. All parts must be in the same assembly/project.
        // 5. You can split the class across multiple files.
        // 6. All parts are combined into one class at compile time.
        // 7. You cannot create objects from individual parts; they represent one class.
        // 8. Members from all parts belong to the same class, so they can access each other's private members.
        // 9. If one part is public, all parts must have the same accessibility.
        // 10. A partial class can also inherit from a base class, but only one part should specify the base class. 
      
    internal abstract partial class Shipment 
    {

        public virtual string TrackingStatus { get; protected set; } = default!;
        
        public string GetTrackingStatus(Shipment shipment)
        {
            if (shipment is null)
                return $"Shipment Doesnt Exist and Doesnt has a TrackingStatus! ";


            return shipment.TrackingStatus;
                

        }
        public void UpdateTrackingStatus(Shipment shipment, string status)
        {
            OnTrackingStatusChanged(shipment, status);
         
        }


        // Must Have access modifier if it's partial Method and implemented in the second class with the same method
        // Signature [ Name , DataType in parameter , No of parameters, order]
        public partial void OnTrackingStatusChanged (Shipment shipment, string newStatus);



    }
        
}
