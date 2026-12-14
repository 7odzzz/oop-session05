using System;
using System.Collections.Generic;
using System.Text;

namespace Lec_5_Oop_Assigment
{
    internal static class DeliveryUtilities
    {
        public static void  PrintSeperator()
        {
            Console.WriteLine("========================================");

        }

        public static void PrintSystemTitle(DeliveryCenter deliveryCenter)
        {

            PrintSeperator();
            Console.WriteLine(deliveryCenter.CenterName);
            PrintSeperator();

        }
    }
}
