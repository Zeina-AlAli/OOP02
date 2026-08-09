using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment07
{
    internal class ExpressShipment : Shipment
    {
        //Property
        private decimal extrafee;
        public decimal ExtraFee
        {
            get { return (decimal)base.EstimatedCost + extrafee; }
            set { if (value >= 0) { extrafee = value; } }
        }
        public ExpressShipment(string trackingCode, string description, double weight, decimal deliveryfee, DeliveryAddress destination, decimal ExtraFee) : base(trackingCode, description, weight, deliveryfee, destination)
        {
            ExtraFee = extrafee;
        }

    
        
    }
}
