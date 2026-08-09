using static System.Net.Mime.MediaTypeNames;

namespace Assignment07
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1 Part1 :
            ////a.
            //Console.WriteLine("Class: A class is a reference type. It supports inheritance and can contain fields, properties, methods, and constructors.");
            //Console.WriteLine("Struct: A struct is a value type. It does not support inheritance from other classes or structs.");

            ////b.
            //Console.WriteLine("Because classes support inheritance, polymorphism, and reference sharing, making large applications easier to organize, reuse, and maintain.");
            #endregion

            #region Q2 Part1 :
            ////a.
            //Console.WriteLine("Shipment");
            ////b.
            //Console.WriteLine("ExpreeShipment");
            ////c.
            //Console.WriteLine("TrackingCode");
            ////d.
            //Console.WriteLine("It reuses common code, reduces duplication, and makes the code easier to maintain.");
            #endregion

            #region Part2 :
//            //1. DeliveryCengter object
//            DeliveryCenter deliveryCenter = new DeliveryCenter();

//            //2. CenterName from user
//            Console.Write("Enter center name: ");
//            string name = Console.ReadLine();
//            deliveryCenter.CenterName = name;
//            Console.WriteLine();
//;
//            //6.1. Read standardshipment data from user
//            Console.WriteLine("Enter Standard Shipment data: ");
//            Console.Write("\nTracking Code: ");
//            string tc = Console.ReadLine();
//            Console.Write("\nDescription: ");
//            string description = Console.ReadLine();
//            Console.Write("\nWeight: ");
//            double weight = double.Parse(Console.ReadLine());
//            Console.Write("\nDelivery Fee: ");
//            decimal deliveryfee = decimal.Parse(Console.ReadLine());
//            Console.Write("\nCity: ");
//            string city = Console.ReadLine();
//            Console.Write("\nStreet: ");
//            string street = Console.ReadLine();
//            Console.Write("\nBuilding Number: ");
//            int num = int.Parse(Console.ReadLine());
//            DeliveryAddress destination = new DeliveryAddress(city, street, num);

//            //3. StandardShipment
//            StandardShipment standardShipment = new StandardShipment(tc,description,weight,deliveryfee,destination);
//            Console.Clear();
//            Console.WriteLine("Shipment saved successfull");
//            Console.WriteLine();

//            //6.2. Read ExpressShipment data from user
//            Console.WriteLine("Enter Express Shipment data: ");
//            Console.Write("\nTracking Code: ");
//            string tc2 = Console.ReadLine();
//            Console.Write("\nDescription: ");
//            string description2 = Console.ReadLine();
//            Console.Write("\nWeight: ");
//            double weight2 = double.Parse(Console.ReadLine());
//            Console.Write("\nDelivery Fee: ");
//            decimal deliveryfee2 = decimal.Parse(Console.ReadLine());
//            Console.Write("\nExtra Fee: ");
//            decimal extrafee2 = decimal.Parse(Console.ReadLine());
//            Console.Write("\nCity: ");
//            string city2 = Console.ReadLine();
//            Console.Write("\nStreet: ");
//            string street2 = Console.ReadLine();
//            Console.Write("\nBuilding Number: ");
//            int num2 = int.Parse(Console.ReadLine());
//            DeliveryAddress destination2 = new DeliveryAddress(city2, street2, num2);

//            //4. ExpressShipment
//            ExpressShipment expressShipment = new ExpressShipment(tc2,description2,weight2,deliveryfee2,destination2,extrafee2);
//            Console.Clear();
//            Console.WriteLine("Shipment saved successfull");
//            Console.WriteLine();

//            // 6.3. read InternationalShipment data from user
//            Console.WriteLine("Enter International shipment data: ");
//            Console.Write("\nTracking Code: ");
//            string tc3 = Console.ReadLine();
//            Console.Write("\nDescription: ");
//            string description3 = Console.ReadLine();
//            Console.Write("\nWeight: ");
//            double weight3 = double.Parse(Console.ReadLine());
//            Console.Write("\nDelivery Fee: ");
//            decimal deliveryfee3 = decimal.Parse(Console.ReadLine());
//            Console.Write("\nDestination Country: ");
//            string destCountry = Console.ReadLine();
//            Console.Write("\nCustomer Fee: ");
//            decimal customerfee3 = decimal.Parse(Console.ReadLine());
//            Console.Write("\nCity: ");
//            string city3 = Console.ReadLine();
//            Console.Write("\nStreet: ");
//            string street3 = Console.ReadLine();
//            Console.Write("\nBuilding Number: ");
//            int num3 = int.Parse(Console.ReadLine());
//            DeliveryAddress destination3 = new DeliveryAddress(city3, street3, num3);

//            //5. ingternationalshipment object
//            InternationalShipment internationalShipment = new InternationalShipment(destCountry, customerfee3, tc3,  description3, weight3, deliveryfee3, destination3);
//            Console.Clear();
//            Console.WriteLine("Shipment saved successfully");

//            // 7.Add Shipments 
//            deliveryCenter.AddShipment(standardShipment);
//            deliveryCenter.AddShipment(expressShipment);
//            deliveryCenter.AddShipment(internationalShipment);

//            // 8.Print shipments
//            Console.WriteLine("\n----All Shipment data----\n");
//            deliveryCenter.PrintAllShipments();

//            // 9. Search using tracking code
//            Console.WriteLine("Enter tracking code to search: ");
//            string tracode = Console.ReadLine();
//            Shipment? result =deliveryCenter[tracode];
//            Console.Clear();
//            if (result != null)
//            {
//                Console.WriteLine("\nShipment found: \n");
//                result.PrintShipment();
//            }
//            else
//            {
//                Console.WriteLine("Shipment not found.");
//            }

//            // 10. Remove shipment
//            Console.WriteLine("Enter tracking code to remove: ");
//            string code = Console.ReadLine();

//            deliveryCenter.RemoveShipment(code);
//            Console.Clear();
//            Console.WriteLine("\nShipment is removed");

//            // 11. print remaining shipment
//            Console.WriteLine("\nRemaining Shipments: \n");
//            deliveryCenter.PrintAllShipments();
            #endregion

            }

        }
    }

