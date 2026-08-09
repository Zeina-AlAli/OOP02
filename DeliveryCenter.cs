using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment07
{
    internal class DeliveryCenter
    {

       public string CenterName {  get; set; }

      private Shipment?[] shipments = new Shipment?[20];
        public Shipment? this[int index]
        {
            get 
            { 
                    if(index >= 0 && index < shipments.Length)
                    {
                     return shipments[index];
                    }
                return null; 
            }
            set 
            {

                if (index >= 0 && index < shipments.Length)
                {
                    if (value != null)
                    {
                        shipments[index] = value;
                    }
                }
                
            }

        }
        public Shipment? this[string trackingCode]
        {
            get
            {
             if(shipments != null && trackingCode != null)
                {
                    foreach (Shipment shipment in shipments)
                    {
                        if (shipment is not null)
                            if (shipment.TrackingCode == trackingCode)
                            {
                                return shipment;
                               
                            }
                    }
                }
                return null;
            }
        }
        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i<shipments.Length; i++)
            {
                if (shipments[i]== null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        //Assignment02 Methods:
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i< shipments.Length; i++)
            {
               if(shipments[i] is not null)

                    if (shipments[i].TrackingCode == trackingCode)
                    {
                       shipments[i] = null; return true;
                    }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            
            for (int i =0; i< shipments.Length; i++)
            {
                if(shipments[i] != null)
                {
                  shipments[i].PrintShipment();
                }
            }
            //foreach( Shipment shipment in shipments)
            //{
            //    Console.WriteLine(shipment);
                
            //}


        }
    }
}
