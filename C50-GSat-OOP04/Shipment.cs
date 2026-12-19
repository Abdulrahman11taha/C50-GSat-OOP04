using System;
using System.Collections.Generic;
using System.Text;


using System;

namespace SmartDeliverySystem
{
    public abstract class Shipment
    {
        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;

        public string TrackingCode
        {
            get { return _trackingCode; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _trackingCode = value;
            }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value;
            }
        }

        public decimal Weight
        {
            get { return _weight; }
            set
            {
                if (value > 0)
                    _weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return _deliveryFee; }
            private set
            {
                if (value > 0)
                    _deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        // Abstract Property
        public abstract decimal EstimatedCost { get; }

        // Constructor 1
        public Shipment(string trackingCode)
        {
            _trackingCode = "DEFAULT-000";
            _description = "Unknown";
            _weight = 1;
            _deliveryFee = 50;

            Destination = new DeliveryAddress(
                "Unknown", "Unknown", 0);

            TrackingCode = trackingCode;
        }

        // Constructor 2 - Constructor Chaining
        public Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : this(trackingCode)
        {
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        // Method Overloading - Version 1
        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
                Weight = newWeight;
        }

        // Method Overloading - Version 2
        public void UpdateWeight(
            decimal newWeight,
            decimal packingWeight)
        {
            if (newWeight > 0 && packingWeight >= 0)
                Weight = newWeight + packingWeight;
        }

        // Abstract Method
        public abstract void PrintShipment();
    }
}

