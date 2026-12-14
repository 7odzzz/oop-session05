using Lec_5_Oop_Assigment.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lec_5_Oop_Assigment.Shipments
{
    internal static class ShipmentExtensions // Extend methods must be in static class
    {
        public static string GetSummary(this Shipment shipment)
        {
            /*
             * Tracking Code, Shipment Type, Weight, and Tracking Status. 
                SH001 | Standard | 3 KG | In Transit
            
             */
            ITrackable trackable = (ITrackable)shipment;


            return $"Tracking Code: {shipment.TrackingCode} | Type of Shipment: {shipment.GetType().Name} | Weight: {shipment.Weight} KG | TrackingStatus: {trackable.GetTrackingStatus()} | ";

        }

        public static bool IsDelivered(this Shipment shipment)
        {
            // tracking status is Delivered. 
            if (shipment is ITrackable trackable)
            {
                if (trackable.GetTrackingStatus().Contains("Has Been Delivered") )
                    return true;
               
            }
                return false;
        }

    }
}
