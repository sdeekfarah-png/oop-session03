namespace oopAssiment2Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            // a) Overloading : two methods with the same name and diffrent in parameters
            //overriding : tweo methods with the same name and diffrent implementation

            // b) static binding :The method to be called is determined at compile time.
            //Dynamic Binding:The method to be called is determined at runtime, based on the actual object type
            #endregion

            #region Q2
            // a)seald class means =>no any class cn inhret from seald class
            //b)Sealed Class: A class that cannot be inherited     Sealed Method: A method that cannot be overridden in derived classes.
            //c)No, a sealed method cannot be overridden because it prevents derived classes from changing its implementation

            #endregion

            //a
            Driver driver = new Driver(10 , "Ahmed ", "01027225896");
            //b
            DeliveryCenter center = new DeliveryCenter();
            //c
            center.Driver = driver;

            //d

            Console.WriteLine("Enter Standard Shipment Data");

            Console.Write("Tracking Code: ");
            string standardTrackingCode = Console.ReadLine();

            Console.Write("Description: ");
            string standardDescription = Console.ReadLine();

            Console.Write("Weight: ");
            decimal standardWeight = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal standardDeliveryFee = decimal.Parse(Console.ReadLine());

            Console.Write("Destination City: ");
            string standardCity = Console.ReadLine();

            Console.Write("Destination Street: ");
            string standardStreet = Console.ReadLine();

            Console.Write("Building Number: ");
            int standardBuildingNumber = int.Parse(Console.ReadLine());

            DeliveryAddress standardAddress =
                new DeliveryAddress(standardCity, standardStreet, standardBuildingNumber);

            StandardShipment standardShipment =
                new StandardShipment(standardTrackingCode, standardWeight,
                standardDescription, standardDeliveryFee, standardAddress);

            //e
            Console.WriteLine("Enter Express Shipment Data");

            Console.Write("Tracking Code: ");
            string expressTrackingCode = Console.ReadLine();

            Console.Write("Description: ");
            string expressDescription = Console.ReadLine();

            Console.Write("Weight: ");
            decimal expressWeight = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal expressDeliveryFee = decimal.Parse(Console.ReadLine());

            Console.Write("Destination City: ");
            string expressCity = Console.ReadLine();

            Console.Write("Destination Street: ");
            string expressStreet = Console.ReadLine();

            Console.Write("Building Number: ");
            int expressBuildingNumber = int.Parse(Console.ReadLine());

            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine());

            DeliveryAddress expressAddress =
                new DeliveryAddress(expressCity, expressStreet, expressBuildingNumber);

            ExpressShipment expressShipment =
                new ExpressShipment(expressTrackingCode, expressWeight,
                expressDescription, expressDeliveryFee, expressAddress, extraFee);

            //f
            Console.WriteLine("Enter International Shipment Data");

            Console.Write("Tracking Code: ");
            string internationalTrackingCode = Console.ReadLine();

            Console.Write("Description: ");
            string internationalDescription = Console.ReadLine();

            Console.Write("Weight: ");
            decimal internationalWeight = decimal.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal internationalDeliveryFee = decimal.Parse(Console.ReadLine());

            Console.Write("Destination City: ");
            string internationalCity = Console.ReadLine();

            Console.Write("Destination Street: ");
            string internationalStreet = Console.ReadLine();

            Console.Write("Building Number: ");
            int internationalBuildingNumber = int.Parse(Console.ReadLine());

            Console.Write("Destination Country: ");
            string destinationCountry = Console.ReadLine();

            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine());

            DeliveryAddress internationalAddress =
                new DeliveryAddress(internationalCity, internationalStreet, internationalBuildingNumber);

            InternationalShipment internationalShipment =
                new InternationalShipment(internationalTrackingCode, internationalWeight,
                internationalDescription, internationalDeliveryFee, internationalAddress,
                destinationCountry, customsFee);
            //g
            center.AddShipment(standardShipment);
            center.AddShipment(expressShipment);
            center.AddShipment(internationalShipment);
            //h
            Console.Clear();
            center.PrintAllShipments();
            //i
            DeliveryHelper.PrintShipmentDetails(standardShipment);

            DeliveryHelper.PrintShipmentDetails(expressShipment);

            DeliveryHelper.PrintShipmentDetails(internationalShipment);
            //j
            standardShipment.UpdateWeight(50);
            standardShipment.UpdateWeight(50, 10);
            //k
            Shipment[] shipments =
            {
                standardShipment,
                 expressShipment,
                 internationalShipment
             };

            foreach (Shipment shipment in shipments)
            {
                shipment.PrintShipment();
            }
            //l
            // Sealed class: Cannot be inherited by another class.
            //    class TestShipment : CompletedShipment
            //{
            //}  

            // Sealed method: Cannot be overridden by any derived class.
        //    class TestPriorityShipment : PriorityInternationalShipment
        //{
        //    public override void GenerateCustomsReport()
        //    {
        //        Console.WriteLine("Test Report");
        //    }
        //}

    }
    }
}
