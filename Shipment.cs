namespace Assignment_9
{
    public abstract partial class Shipment
    {
        private static int TotalShipmentsCreated;
        private readonly string trackingCode;
        private string description = "Unknown";
        private decimal weight = 1m;
        private decimal deliveryFee = 50m;
        private DeliveryAddress destination;

        public string TrackingCode
        {
            get { return trackingCode; }
        }

        public string Description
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

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (CanCalculateCost(value, deliveryFee, Surcharge))
                {
                    weight = value;
                }
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0 && CanCalculateCost(weight, value, Surcharge))
                {
                    deliveryFee = value;
                }
            }
        }

        public DeliveryAddress Destination
        {
            get { return destination; }
            set { destination = new DeliveryAddress(value); }
        }

        public abstract decimal EstimatedCost { get; }

        protected virtual decimal Surcharge
        {
            get { return 0m; }
        }

        static Shipment()
        {
            TotalShipmentsCreated = 0;
            Console.WriteLine("Shipment System Initialized");
        }

        protected Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1m, 50m, new DeliveryAddress("Unknown", "Unknown", 0))
        {
        }

        protected Shipment(string trackingCode, string description, decimal weight,
                           decimal deliveryFee, DeliveryAddress destination,
                           string initialStatus = "Ready")
        {
            this.trackingCode = string.IsNullOrWhiteSpace(trackingCode) ? "Unknown" : trackingCode;
            Description = description;
            this.destination = new DeliveryAddress(destination);
            TrackingStatus = initialStatus;

            if (deliveryFee > 0 && CanCalculateCost(weight, deliveryFee))
            {
                this.weight = weight;
                this.deliveryFee = deliveryFee;
            }
            else
            {
                if (CanCalculateCost(weight, this.deliveryFee))
                {
                    this.weight = weight;
                }

                if (deliveryFee > 0 && CanCalculateCost(this.weight, deliveryFee))
                {
                    this.deliveryFee = deliveryFee;
                }
            }

            TotalShipmentsCreated++;
        }

        public static int GetTotalShipmentsCreated()
        {
            return TotalShipmentsCreated;
        }

        public Shipment CopyShipment()
        {
            return DeepCopy();
        }

        public Shipment ShallowCopy()
        {
            Shipment copy = (Shipment)MemberwiseClone();
            TotalShipmentsCreated++;
            return copy;
        }

        public Shipment DeepCopy()
        {
            Shipment copy = ShallowCopy();
            copy.Destination = Destination;
            return copy;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;
        }

        public void UpdateWeight(decimal newWeight)
        {
            Weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight, decimal packingWeight)
        {
            if (newWeight > 0 && packingWeight >= 0 && newWeight <= decimal.MaxValue - packingWeight)
            {
                UpdateWeight(newWeight + packingWeight);
            }
        }

        public abstract void PrintShipment();

        protected decimal CalculateBaseCost()
        {
            return CalculateBaseCost(Weight, DeliveryFee);
        }

        protected virtual void PrintDetails()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        }

        partial void OnTrackingStatusChanged(string newStatus)
        {
            Console.WriteLine($"Tracking status changed to: {newStatus}");
        }

        private static decimal CalculateBaseCost(decimal weight, decimal deliveryFee)
        {
            return deliveryFee + weight * 5m;
        }

        internal static bool CanCalculateCost(decimal weight, decimal deliveryFee, decimal surcharge = 0m)
        {
            if (weight <= 0 || deliveryFee < 0 || surcharge < 0)
            {
                return false;
            }

            try
            {
                _ = CalculateBaseCost(weight, deliveryFee) + surcharge;
                return true;
            }
            catch (OverflowException)
            {
                return false;
            }
        }
    }
}
