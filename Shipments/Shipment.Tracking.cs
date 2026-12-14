using System;
using System.Collections.Generic;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Channels;

namespace Lec_5_Oop_Assigment.Shipments
{
    internal abstract partial class Shipment
    {
        public string TrackingStatus { get; set; }

     

        public string GetTrackingStatus() // ordinary method
        {
            return TrackingStatus; 
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            TrackingStatus = newStatus;
            OnTrackingStatusChanged(TrackingStatus);  // skip if not implemented

        }

         partial void OnTrackingStatusChanged(string newStatus); //Declaration not implementation   
    }
        
}
