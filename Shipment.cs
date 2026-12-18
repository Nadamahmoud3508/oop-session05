using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment01S01
{
    public abstract class Shipment
    {

        private string? trackingCode;
        private string? description;
        private decimal weight;
        private decimal deliveryFee;

        public DeliveryAddress Destination { get; set; }

        // Read Only Property
        public string? TrackingCode
        {
            get { return trackingCode; }
        }

        // Read Write Property
        public string? Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
            }
        }

        // Read Write Property
        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                {
                    weight = value;
                }
            }
        }

        // Public Getter - Private Setter
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                {
                    deliveryFee = value;
                }
            }
        }

        // Abstract Property
        public abstract decimal EstimatedCost { get; }

        // Constructor 1
        public Shipment(string? trackingCode, string? description, decimal weight)
            : this(trackingCode, description, weight, 50m, new DeliveryAddress())
        {
        }

        // Constructor 2
        public Shipment(string? trackingCode, string? description,
            decimal weight, decimal deliveryFee, DeliveryAddress destination)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Invalid Tracking Code");

            this.trackingCode = trackingCode;

            Description = string.IsNullOrWhiteSpace(description)
                ? "Unknown" : description;

            Weight = weight > 0 ? weight : 1m;

            DeliveryFee = deliveryFee > 0 ? deliveryFee : 50m;

            Destination = destination;
        }

        // Update Delivery Fee
        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        }

        // Abstract Method
        public abstract void PrintShipment();

        // Update Weight - Method Overloading
        public void UpdateWeight(decimal weight)
        {
            Weight = weight;
        }

        public void UpdateWeight(decimal weight, decimal packingWeight)
        {
            Weight = weight + packingWeight;
        }







    }
}
