
using Assignment01S01;
using Assignment02S02;
using Assignment04S04;
using System;

namespace Assignment01s01
{
    internal class DeliveryCenter
    {
        public string? CenterName { get; set; }

        private Shipment?[] shipments;
        private int count;

        public Driver Driver { get; set; }

        // Constructor 1
        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            shipments = new Shipment?[20];
            count = 0;
        }

        // Constructor 2
        public DeliveryCenter()
        {
            shipments = new Shipment?[10];
            count = 0;
        }

        // Integer Indexer
        public Shipment? this[int index]
        {
            get
            {
                if (index >= 0 && index < count)
                {
                    return shipments[index];
                }

                return null;
            }

            set
            {
                if (index >= 0 && index < shipments.Length)
                {
                    shipments[index] = value;
                }
            }
        }

        // String Indexer
        public Shipment? this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < count; i++)
                {
                    if (shipments[i]?.TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }

                return null;
            }
        }

        // Add Shipment
        public void AddShipment(Shipment shipment)
        {
            if (count < shipments.Length)
            {
                shipments[count] = shipment;
                count++;
            }
        }

        // Remove Shipment
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i]?.TrackingCode == trackingCode)
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }

                    shipments[count - 1] = null;
                    count--;

                    return true;
                }
            }

            return false;
        }

        // Print All Shipments
        public void PrintAllShipments()
        {
            for (int i = 0; i < count; i++)
            {
                shipments[i]?.PrintShipment();
                Console.WriteLine("----------------");
            }
        }

        // Print Tracking Statuses
        public void PrintTrackingStatuses()
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i] is ITrackable trackable)
                {
                    Console.WriteLine(trackable.GetTrackingStatus());
                }
            }
        }

    }
}
