namespace Assignment_9
{
    public sealed class CompletedShipment : Shipment, IInsurable
    {
        public override decimal EstimatedCost
        {
            get { return CalculateBaseCost(); }
        }

        public CompletedShipment(string trackingCode, string description, decimal weight,
                                 decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination, "Delivered")
        {
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment");
            PrintDetails();
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
    }
}
