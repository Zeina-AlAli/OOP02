using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment07
{
    internal class InternationalShipment : Shipment

    {
		private string destinationcuntry;

		public string DestinationCountry
		{		
			get { return destinationcuntry; }
			set 
			{ 
				if(string.IsNullOrEmpty(value))
				destinationcuntry = value;
			}
		}

		private decimal customerfee;

		public decimal CustomerFee
		{
			get { return (decimal)base.EstimatedCost + customerfee; }
			set
			{
				if(value>=0)

				customerfee = value; 
			}
		}
		//Constructor
		public InternationalShipment(string destinationcuntry, decimal customerfee, string trackingCode, string description, double weight, decimal deliveryfee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryfee, destination)
		{
			DestinationCountry = destinationcuntry;
			CustomerFee = customerfee;
		}
	}
}
