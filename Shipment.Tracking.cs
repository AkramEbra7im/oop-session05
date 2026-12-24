namespace Assignment_9
{
    public abstract partial class Shipment : ITrackable
    {
        public string TrackingStatus { get; private set; }

        public string GetTrackingStatus()
        {
            if (this.IsDelivered())
            {
                return $"Shipment {TrackingCode} has been Delivered.";
            }

            string status = TrackingStatus == "Out For Delivery" ? "Out for Delivery" : TrackingStatus;
            return $"Shipment {TrackingCode} is {status}.";
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            if (string.IsNullOrWhiteSpace(newStatus))
            {
                return;
            }

            newStatus = newStatus.Trim();
            if (TrackingStatus == newStatus)
            {
                return;
            }

            TrackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }

        partial void OnTrackingStatusChanged(string newStatus);
    }
}
