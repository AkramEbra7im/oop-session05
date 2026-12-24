namespace Assignment_9
{
    public class DeliveryCenter
    {
        private readonly Shipment?[] shipments = new Shipment?[20];

        public string CenterName { get; set; } = "Unknown";
        public Driver? Driver { get; set; }

        public Shipment? this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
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

        public Shipment? this[string trackingCode]
        {
            get
            {
                int index = FindShipmentIndex(trackingCode);
                return this[index];
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            int index = FindShipmentIndex(trackingCode);
            if (index == -1)
            {
                return false;
            }

            shipments[index] = null;
            return true;
        }

        public void PrintAllShipments()
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                Shipment? shipment = this[i];
                if (shipment != null)
                {
                    shipment.PrintShipment();
                    Console.WriteLine();
                }
            }
        }

        public void PrintTrackingStatuses()
        {
            foreach (Shipment? shipment in shipments)
            {
                ITrackable? trackable = shipment;
                if (trackable != null)
                {
                    Console.WriteLine(trackable.GetTrackingStatus());
                }
            }
        }

        private int FindShipmentIndex(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                Shipment? shipment = shipments[i];
                if (shipment != null && shipment.TrackingCode == trackingCode)
                {
                    return i;
                }
            }

            return -1;
        }
    }
}
