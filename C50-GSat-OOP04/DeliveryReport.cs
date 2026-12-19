using System;
using System.Collections.Generic;
using System.Text;


using System;

namespace SmartDeliverySystem
{
    public class DeliveryReport
    {
        public void PrintShipment(ITrackable shipment)
        {
            if (shipment != null)
            {
                Console.WriteLine(shipment.GetTrackingStatus());
            }
        }

        public void PrintInsurance(IInsurable shipment)
        {
            if (shipment != null)
            {
                Console.WriteLine(
                    $"Insurance Cost: {shipment.CalculateInsurance():F2} EGP");
            }
        }
    }
}

