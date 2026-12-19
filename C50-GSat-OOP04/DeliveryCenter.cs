using System;
using System.Collections.Generic;
using System.Text;


using System;

namespace SmartDeliverySystem
{
    public class DeliveryCenter
    {
        private Shipment[] _shipments;
        private int _count;

        public string CenterName { get; set; }

        // Aggregation
        public Driver Driver { get; set; }

        public DeliveryCenter(string centerName, int capacity = 20)
        {
            CenterName = centerName;

            if (capacity <= 0)
                capacity = 20;

            _shipments = new Shipment[capacity];
            _count = 0;
        }

        // Integer Indexer
        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < _count)
                    return _shipments[index];

                return null;
            }
            set
            {
                if (index >= 0 && index < _count)
                    _shipments[index] = value;
            }
        }

        // String Indexer
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < _count; i++)
                {
                    if (string.Equals(
                        _shipments[i].TrackingCode,
                        trackingCode,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        return _shipments[i];
                    }
                }

                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment != null && _count < _shipments.Length)
            {
                _shipments[_count] = shipment;
                _count++;

                return true;
            }

            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                return false;

            for (int i = 0; i < _count; i++)
            {
                if (string.Equals(
                    _shipments[i].TrackingCode,
                    trackingCode,
                    StringComparison.OrdinalIgnoreCase))
                {
                    for (int j = i; j < _count - 1; j++)
                    {
                        _shipments[j] = _shipments[j + 1];
                    }

                    _shipments[_count - 1] = null;
                    _count--;

                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine($"Name : {CenterName}");
            Console.WriteLine("==========================================");

            if (Driver != null)
                Console.WriteLine($"Driver : {Driver.FullName}");

            for (int i = 0; i < _count; i++)
            {
                Console.WriteLine("------------------------------------------");

                // Dynamic Binding
                _shipments[i].PrintShipment();

                Console.WriteLine();
            }
        }

        // New Method - Interface Polymorphism
        public void PrintTrackingStatuses()
        {
            Console.WriteLine("Tracking Status");

            for (int i = 0; i < _count; i++)
            {
                ITrackable trackable = _shipments[i] as ITrackable;

                if (trackable != null)
                {
                    Console.WriteLine(trackable.GetTrackingStatus());
                }
            }
        }
    }
}

