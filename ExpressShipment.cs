namespace Assignment_9
{
    public class ExpressShipment : Shipment, IInsurable
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (CanCalculateCost(Weight, DeliveryFee, value))
                {
                    extraFee = value;
                }
            }
        }

        public override decimal EstimatedCost
        {
            get { return CalculateBaseCost() + ExtraFee; }
        }

        protected override decimal Surcharge
        {
            get { return ExtraFee; }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight,
                               decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination, "Out For Delivery")
        {
            ExtraFee = extraFee;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Express Shipment");
            PrintDetails();
            Console.WriteLine($"Extra Fee: {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
    }
}
