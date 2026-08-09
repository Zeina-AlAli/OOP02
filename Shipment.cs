using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment07
{
    
    internal class Shipment
    {
		private string trackingCode;

		public string TrackingCode
		{
			get 
			{ return trackingCode; }

		    set  
			{ 
				if (string.IsNullOrEmpty(value))
				{ return; }

				else
				{ trackingCode = value; }	
		     }
		}
		private string description;

		public string Description
		{

            get
            { return description; }

            set
            {
                if (string.IsNullOrEmpty(value))
                 return; 

                description = value; 
            }
        }

		private double weight;

		public double Weight
		{
			get { return weight; }

			set
			{
                if (value <= 0)  return; 
			
                weight = value; 
               

            }
        }
		private decimal deliveryfee;

		public decimal DeliveryFee
        {
			get { return deliveryfee; }

			private set
            {
                if (value <= 0) return;

                 deliveryfee = value; 
            }
		}

		private DeliveryAddress destination;

		public DeliveryAddress Destination
		{
			get { return destination; }
			set { destination = value; }
		}
		public double EstimatedCost
		{
			get { return (double)DeliveryFee * (Weight * 5.0); }
		}
       
		//Constructors
		public Shipment(string trackingCode) //1
		{
			TrackingCode = trackingCode;
			Description = "Unknown";
			Weight = 1;
			DeliveryFee = 50;
			Destination = default;
        }
		public Shipment(string trackingCode,  string description, double weight, decimal deliveryfee, DeliveryAddress destination) //2
		{
			TrackingCode = trackingCode;
			Destination = destination;
			DeliveryFee = deliveryfee;
			Weight = weight;
			Description = description;
			this.destination = destination;
		}
		// Methods
        public void UpdateDeliveryFee(decimal newFee)
		{
			if(newFee >0)
          DeliveryFee = newFee;
		}
		public void PrintShipment()
		{
			
			Console.WriteLine("TrackingCode: " + TrackingCode);
			Console.WriteLine("Description: " + Description);
		    Console.WriteLine("Weight: "+ Weight);
			Console.WriteLine("DeliveryFee: " + DeliveryFee);
			Console.WriteLine("destination: " + Destination);
			Console.WriteLine("Estimated cost: \n" + EstimatedCost);
			Console.WriteLine("\n--------------------------------------------------\n");
        }
		

		public void ReadShipmentFromUser()
		{
            Console.Write("Tracking Code: ");
            string tc = Console.ReadLine();
            Console.Write("\nDescription: ");
            string description = Console.ReadLine();
            Console.Write("\nWeight: ");
            double weight = double.Parse(Console.ReadLine());
            Console.Write("\nDelivery Fee: ");
            decimal deliveryfee = decimal.Parse(Console.ReadLine());
            Console.Write("City: ");
            string city = Console.ReadLine();
            Console.Write("\nStreet: ");
            string street = Console.ReadLine();
            Console.Write("\nBuilding Number: ");
            int num = int.Parse(Console.ReadLine());
            DeliveryAddress destination = new DeliveryAddress(city, street, num);
        }
 
	}
}
