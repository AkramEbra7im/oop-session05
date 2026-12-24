

/*
Assignment 05 - Part 01

Q1a. Both variables point to the same object.
Q1b. Assignment just copies the reference, so it creates no new object.
Q1c. An object copy makes a new instance. A reference copy shares the instance.

Q2a. A shallow copy makes a new outer object and shares its nested objects.
Q2b. A deep copy also copies the nested objects that can change.
Q2c. With a shallow copy, both shipments use the same address.
Q2d. With a deep copy, each shipment has its own address.
Q2e. Use a deep copy to edit a draft address and keep the original address safe.

Q3a. A static field is shared by the class. An instance field belongs to one object.
Q3b. Call a static method on the class. It needs an object to read instance fields.
Q3c. A static constructor runs once automatically before the class is first used.
Q3d. A static class holds static members. You cannot create an object from it.

Q4a. An extension is a static method you can call like an instance method.
Q4b. Use this on the first parameter.
Q4c. Put it in a static class outside of other classes.
Q4d. It can use public members, but it cannot read private fields directly.

Q5a. A partial class is one class split into parts that compile together.
Q5b. Separate files keep related code together and make it easier to find.
Q5c. A partial method can be declared in one part and written in another.
Q5d. For a simple partial void like this one, the compiler drops the calls
     if the method has no implementation.
*/

namespace Assignment_9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryUtilities.PrintSystemTitle();
            DeliveryCenter center = new DeliveryCenter();
            Driver driver = new Driver(1, "Ahmed Mohamed", "01000000000");
            center.Driver = driver;

            string? centerName = ReadText("Enter Delivery Center Name: ");
            if (centerName == null)
            {
                return;
            }

            center.CenterName = centerName;

            string[] shipmentTypes = { "Standard", "Express", "International" };
            Shipment[] shipments = new Shipment[shipmentTypes.Length];
            ITrackable[] trackableShipments = new ITrackable[shipmentTypes.Length];
            IInsurable[] insurableShipments = new IInsurable[shipmentTypes.Length];
            for (int i = 0; i < shipmentTypes.Length; i++)
            {
                Console.WriteLine();
                Console.WriteLine($"--- Enter {shipmentTypes[i]} Shipment Data ---");
                Shipment? shipment = ReadShipment(shipmentTypes[i]);
                if (shipment == null)
                {
                    return;
                }

                shipments[i] = shipment;
                trackableShipments[i] = shipment;
                insurableShipments[i] = (IInsurable)shipment;

                if (center.AddShipment(shipment))
                {
                    Console.WriteLine("Shipment Added Successfully.");
                }
            }

            Console.WriteLine();
            DeliveryUtilities.PrintTitle($"Delivery Center: {center.CenterName}");
            Console.WriteLine($"Driver: {driver.FullName}");
            center.PrintAllShipments();
            Console.WriteLine($"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();

            DeliveryReport report = new DeliveryReport();
            DeliveryUtilities.PrintTitle("Tracking Status");
            foreach (ITrackable shipment in trackableShipments)
            {
                report.PrintShipment(shipment);
            }

            Console.WriteLine();
            DeliveryUtilities.PrintTitle("Insurance");
            for (int i = 0; i < insurableShipments.Length; i++)
            {
                Console.Write($"{shipmentTypes[i]} Shipment ");
                report.PrintInsurance(insurableShipments[i]);
            }

            Console.WriteLine();
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
            Console.WriteLine();
            DeliveryUtilities.PrintTitle("Printing Shipment[] Using DeliveryHelper");
            foreach (Shipment shipment in shipments)
            {
                DeliveryHelper.PrintShipmentDetails(shipment);
                Console.WriteLine();
            }

            Shipment original = shipments[0];
            Shipment copy = ShowShipmentCopies(original);
            ShowWeightUpdates(copy);
            ShowShipmentExtensions(shipments);
            Console.WriteLine();
            DeliveryUtilities.PrintTitle("Static Utilities");
            Console.WriteLine($"Total Shipments Created: {Shipment.GetTotalShipmentsCreated()}");

            Console.WriteLine();

            Console.Write("Enter Tracking Code to Search: ");
            string? searchCode = Console.ReadLine();
            if (searchCode == null)
            {
                return;
            }

            Shipment? found = center[searchCode.Trim()];
            if (found == null)
            {
                Console.WriteLine("Shipment not found.");
            }
            else
            {
                Console.WriteLine("Shipment found.");
                found.PrintShipment();
            }

            Console.WriteLine();
            Console.Write("Enter Tracking Code to Remove: ");
            string? removeCode = Console.ReadLine();
            if (removeCode == null)
            {
                return;
            }

            if (center.RemoveShipment(removeCode.Trim()))
            {
                Console.WriteLine("Shipment Removed Successfully.");
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            Console.WriteLine();
            DeliveryUtilities.PrintTitle("Remaining Shipments");
            center.PrintAllShipments();

            DeliveryUtilities.PrintTitle("Remaining Tracking Status");
            center.PrintTrackingStatuses();
            Console.WriteLine();
            ShowAddressCopy();
            Console.WriteLine();
            DeliveryUtilities.PrintTitle("Assignment Completed");
        }

        static Shipment? ReadShipment(string shipmentType)
        {
            string? trackingCode = ReadText("Tracking Code: ");
            if (trackingCode == null)
            {
                return null;
            }

            string? description = ReadText("Description: ");
            if (description == null)
            {
                return null;
            }

            decimal? weight = ReadWeight();
            if (weight == null)
            {
                return null;
            }

            decimal? deliveryFee = ReadFee("Delivery Fee: ", weight.Value);
            if (deliveryFee == null)
            {
                return null;
            }

            DeliveryAddress? destination = ReadAddress();
            if (destination == null)
            {
                return null;
            }

            switch (shipmentType)
            {
                case "Standard":
                    return new StandardShipment(trackingCode, description, weight.Value,
                                                deliveryFee.Value, destination);

                case "Express":
                    decimal? extraFee = ReadFee("Extra Fee: ", weight.Value, deliveryFee.Value, true);
                    if (extraFee == null)
                    {
                        return null;
                    }

                    return new ExpressShipment(trackingCode, description, weight.Value,
                                               deliveryFee.Value, destination, extraFee.Value);

                case "International":
                    string? country = ReadText("Destination Country: ");
                    if (country == null)
                    {
                        return null;
                    }

                    decimal? customsFee = ReadFee("Customs Fee: ", weight.Value, deliveryFee.Value, true);
                    if (customsFee == null)
                    {
                        return null;
                    }

                    return new InternationalShipment(trackingCode, description, weight.Value,
                                                     deliveryFee.Value, destination, country,
                                                     customsFee.Value);

                default:
                    return null;
            }
        }

        static DeliveryAddress? ReadAddress()
        {
            string? city = ReadText("City: ");
            if (city == null)
            {
                return null;
            }

            string? street = ReadText("Street: ");
            if (street == null)
            {
                return null;
            }

            while (true)
            {
                Console.Write("Building Number: ");
                string? input = Console.ReadLine();
                if (input == null)
                {
                    return null;
                }

                if (int.TryParse(input, out int buildingNumber))
                {
                    return new DeliveryAddress(city, street, buildingNumber);
                }

                Console.WriteLine("Enter a whole building number.");
            }
        }

        static string? ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (input == null)
                {
                    return null;
                }

                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }

                Console.WriteLine("Enter a value.");
            }
        }

        static decimal? ReadWeight()
        {
            while (true)
            {
                Console.Write("Weight: ");
                string? input = Console.ReadLine();
                if (input == null)
                {
                    return null;
                }

                if (decimal.TryParse(input, out decimal value) && Shipment.CanCalculateCost(value, 0m))
                {
                    return value;
                }

                Console.WriteLine("Enter a valid weight greater than 0.");
            }
        }

        static decimal? ReadFee(string prompt, decimal weight, decimal baseFee = 0m, bool allowZero = false)
        {
            while (true)
            {
                Console.Write(prompt);
                string? input = Console.ReadLine();
                if (input == null)
                {
                    return null;
                }

                if (decimal.TryParse(input, out decimal value)
                    && (allowZero || value > 0)
                    && Shipment.CanCalculateCost(weight, baseFee, value))
                {
                    return value;
                }

                if (allowZero)
                {
                    Console.WriteLine("Enter a valid fee of 0 or more.");
                }
                else
                {
                    Console.WriteLine("Enter a valid fee greater than 0.");
                }
            }
        }

        static Shipment ShowShipmentCopies(Shipment original)
        {
            DeliveryUtilities.PrintTitle("Object Copying");
            Shipment assigned = original;
            Console.WriteLine($"Original Shipment: {original.TrackingCode}");
            Console.WriteLine($"Assigned Shipment: {assigned.TrackingCode}");
            Console.WriteLine($"Same Object: {object.ReferenceEquals(original, assigned)}");
            Shipment copy = original.CopyShipment();
            Console.WriteLine($"CopyShipment gives a new object: {!object.ReferenceEquals(original, copy)}");
            Console.WriteLine();

            DeliveryUtilities.PrintTitle("Shallow Copy");
            Shipment shallow = original.ShallowCopy();
            string originalCity = original.Destination.City;
            string changedCity = originalCity == "Giza" ? "Cairo" : "Giza";
            Console.WriteLine($"Original Shipment Address: {originalCity}");
            Console.WriteLine($"Copied Shipment Address: {shallow.Destination.City}");
            shallow.Destination.City = changedCity;
            Console.WriteLine($"Original Address After Change: {original.Destination.City}");
            Console.WriteLine($"Copied Address After Change: {shallow.Destination.City}");
            Console.WriteLine($"Same Shipment Object: {object.ReferenceEquals(original, shallow)}");
            Console.WriteLine($"Same DeliveryAddress Object: {object.ReferenceEquals(original.Destination, shallow.Destination)}");
            original.Destination.City = originalCity;
            Console.WriteLine();

            DeliveryUtilities.PrintTitle("Deep Copy");
            Shipment deep = original.DeepCopy();
            Console.WriteLine($"Original Shipment Address: {original.Destination.City}");
            Console.WriteLine($"Copied Shipment Address: {deep.Destination.City}");
            deep.Destination.City = changedCity;
            Console.WriteLine($"Original Address After Change: {original.Destination.City}");
            Console.WriteLine($"Copied Address After Change: {deep.Destination.City}");
            Console.WriteLine($"Same Shipment Object: {object.ReferenceEquals(original, deep)}");
            Console.WriteLine($"Same DeliveryAddress Object: {object.ReferenceEquals(original.Destination, deep.Destination)}");
            Console.WriteLine();
            return copy;
        }

        static void ShowWeightUpdates(Shipment example)
        {
            DeliveryUtilities.PrintTitle("Updating Weight");
            Console.WriteLine($"Original Weight: {example.Weight} KG");
            example.UpdateWeight(5m);
            Console.WriteLine($"Updated Weight: {example.Weight} KG");
            example.UpdateWeight(5m, 0.5m);
            Console.WriteLine($"Updated Weight After Packing: {example.Weight} KG");
        }

        static void ShowShipmentExtensions(Shipment[] shipments)
        {
            Console.WriteLine();
            Shipment standard = shipments[0];
            standard.UpdateTrackingStatus("In Transit");
            DeliveryUtilities.PrintTitle("Extension Methods");
            foreach (Shipment shipment in shipments)
            {
                Console.WriteLine(shipment.GetSummary());
            }

            Console.WriteLine($"{standard.TrackingCode} Is Delivered: {standard.IsDelivered()}");
            Console.WriteLine($"{shipments[2].TrackingCode} Is Delivered: {shipments[2].IsDelivered()}");
            Console.WriteLine();
            DeliveryUtilities.PrintTitle("Tracking Status");
            standard.UpdateTrackingStatus("Out For Delivery");
            Console.WriteLine();
            DeliveryUtilities.PrintTitle("Partial Method");
            standard.UpdateTrackingStatus("Delivered");
        }

        static void ShowAddressCopy()
        {
            DeliveryUtilities.PrintTitle("Address Copy Test");
            DeliveryAddress original = new DeliveryAddress("Cairo", "Tahrir Street", 15);
            DeliveryAddress copy = new DeliveryAddress(original);
            copy.Street = "Makram Ebeid Street";
            copy.BuildingNumber = 20;
            Console.WriteLine($"Original Address: {original.GetFullAddress()}");
            Console.WriteLine($"Copied Address: {copy.GetFullAddress()}");
        }
    }
}
