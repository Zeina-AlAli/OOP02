using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment07
{
    internal class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, double weight, decimal deliveryfee, DeliveryAddress destination) :base( trackingCode,  description,  weight,  deliveryfee,  destination)
        {

        }
    }
}
