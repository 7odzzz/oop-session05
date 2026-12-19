using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Channels;

namespace Lec_5_Oop_Assigment.Shipments
{
    internal abstract partial class Shipment
    {
        #region Fields

        private string? trackingCode;
        private string? description;
        private decimal weight;
        private decimal deliveryFee;
        public static int TotalShipmentsCreated;

        #endregion




        #region Properties
        public DeliveryAddress Destination { get; set; }

        public string? TrackingCode
        {
            get
            {
                return trackingCode;
            }

            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    return;
                }
                trackingCode = value;
            }
        }

        public string? Description
        {
            get
            {
                return description;
            }

            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    return;
                }
                description = value;
            }
        }

        public decimal Weight
        {
            get
            {
                return weight;
            }
            set
            {
                if (value < 0)
                    return;
                weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get
            {
                return deliveryFee;
            }
            private set
            {
                if (value < 0)
                    return;
                deliveryFee = value;
            }
        }

        public abstract decimal EstimatedCost { get; }  // Read only

        #endregion


        #region CTOR
        static Shipment()
        {
            Console.WriteLine("=====================================");
            Console.WriteLine("Smart Delivery Management System ");
           
            
            Console.WriteLine("=====================================\n");
            Console.WriteLine("Shipment System Initialized ");
            Console.WriteLine("\n=====================================");

            TotalShipmentsCreated = 0;

        }


        public Shipment(string? trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress(); //default address
            TotalShipmentsCreated++; 
        }

        public Shipment(string? trackingCode, string? description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : this(trackingCode) // init with default values
        {
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        #endregion


        #region Mehtods
        public abstract void PrintShipment();

        public void UpdateDeliveryFee(decimal newFee) => DeliveryFee = newFee > 0 ? newFee : DeliveryFee;



        // version 1 : replaces the weight
        public bool WeightUpdate(Shipment shipment, decimal newWeight)
        {
            if (shipment is null || newWeight < 0)
            {
                Console.WriteLine("Weight is not updated");
                return false;
            }

            decimal oldWeight = shipment.Weight;
            shipment.Weight = newWeight;
            Console.WriteLine($"Weight Updated From {oldWeight} KG To {newWeight} KG");
            return true;
        }


        // overloaded method by orderring
        // version 2 : adds the packing weight
        public bool WeightUpdate(decimal packingWeight, Shipment shipment)
        {
            if (shipment is null || packingWeight < 0)
            {
                Console.WriteLine("PackingWeight is not updated");
                return false;
            }

            shipment.Weight += packingWeight;
            Console.WriteLine($"Weight After adding the extra packing weight {shipment.Weight}");
            return true;
        }

        public Shipment CopyShipment(Shipment shipment) // shipment object kolo b null
        {
            if (shipment is null) 
            {
              Console.WriteLine($"Shipment  Cannot be null");
                return null!;
            }
            

            Shipment shipment1 = shipment;
            return shipment1;  

        }   // Revise

        public Shipment ShallowCopy()
        {
            return (Shipment) /*this. [with it or not both are same]*/ MemberwiseClone(); // Return shallow copy
        }

        public Shipment DeepCopy()
        {
            // 1. User defined implement
            // 2. IClonable
            // 3. Serialization

            Shipment shipment = (Shipment)MemberwiseClone(); // akhdna shallow copy

            shipment.Destination = new DeliveryAddress(shipment.Destination.BuildingNumber, shipment.Destination.City, shipment.Destination.Street); // khalena Destination yeshawer aala diffrent obj 
            return shipment; // new obj returned

        }

        //partial void OnTrackingStatusChanged(string newStatus)
        //{
        //    Console.WriteLine($"Tracking status changed to: {newStatus}");
        //}

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;

        }

        // Must be the same Method 
        public partial void OnTrackingStatusChanged(Shipment shipment, string newStatus)
        {
            if (shipment is null)
            {
                Console.WriteLine($"Shipment Doesnt Exist and Cannot Update TrackingStatus! ");
                return;
            }
            shipment.TrackingStatus = newStatus; 
            Console.WriteLine($"[ {shipment.GetType().Name} ] is Updated and it's {newStatus}");



        }


        #endregion

    }

}
