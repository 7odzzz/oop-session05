using Lec_5_Oop_Assigment.Shipments;
using System;
using System.Collections.Generic;
using System.Text;

namespace Lec_5_Oop_Assigment.HelperMethods
{
    internal class Helper
    {

        public static void ReadInputs
            (
            out string trackingCode ,out string description , out decimal weight
            , out decimal deliveryFee , out DeliveryAddress deliveryAddress
            )
        {
            trackingCode = ReadString("Enter Shipment [Tracking Code]: ");
            description = ReadString("Enter Shipment [Description]: ");
            weight = ReadDecimal("Enter Shipment [Weight]: ");
            deliveryFee = ReadDecimal("Enter Shipment [DeliveryFee]: ");
           string city = ReadString("Enter Shipment [City]: ");
           string street = ReadString("Enter Shipment [street]: ");
           int buildingNumber = ReadInt("Enter Shipment [Building Number]: ");

            deliveryAddress = new DeliveryAddress(buildingNumber,city,street);
        }

        public static string ReadString(string message)
        {
            string value = message;
            do
            {
                Console.WriteLine(message);
                value = Console.ReadLine();

            } while (string.IsNullOrWhiteSpace(value));

            return value;
        }

        public static int ReadInt(string message)
        {
            int number;
            bool isParsed;
            do
            {
                Console.WriteLine(message);
                isParsed = int.TryParse(Console.ReadLine(), out number);

            } while (!isParsed || number < 0);
            return number;
        }

        public static decimal ReadDecimal(string message)
        {
            decimal number;
            bool isParsed;
            do
            {
                Console.WriteLine(message);
                isParsed = decimal.TryParse(Console.ReadLine(), out number);

            } while (!isParsed || number < 0);
            return number;
        }

        public static StandardShipment ReadStandardShipment()
        {
            Console.WriteLine("======================");
            Console.WriteLine("Standard Shipment");
            Console.WriteLine("======================");

            ReadInputs(
            out string trackingCode, out string description, out decimal weight
            , out decimal deliveryFee, out DeliveryAddress deliveryAddress
            );

            return new StandardShipment(trackingCode, description, weight, deliveryFee, deliveryAddress);
        }
        
        public static ExpressShipment ReadExpressShipment()
        {
            Console.WriteLine("======================");
            Console.WriteLine("Express Shipment");
            Console.WriteLine("======================");

            ReadInputs(
            out string trackingCode, out string description, out decimal weight
            , out decimal deliveryFee, out DeliveryAddress deliveryAddress
            );

            decimal extraFee = ReadDecimal("Enter Shipment [Extra Fee]: ");


            return new ExpressShipment(trackingCode, description, weight, deliveryFee, deliveryAddress,extraFee);
        }
       
        public static InterNationalShipment ReadInterNationalShipment()
        {
            Console.WriteLine("======================");
            Console.WriteLine("International Shipment");
            Console.WriteLine("======================");

            ReadInputs(
            out string trackingCode, out string description, out decimal weight
            , out decimal deliveryFee, out DeliveryAddress deliveryAddress
            );

            string destinationCountry = ReadString("Enter Shipment [Destination Country]: ");
            decimal customFee = ReadDecimal("Enter Shipment [CustomFee]: ");


            return new InterNationalShipment(trackingCode, description, weight, deliveryFee, deliveryAddress, destinationCountry, customFee);
        }
    }
}
