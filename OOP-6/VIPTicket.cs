using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_6
{
    internal class VIPTicket : Ticket, Iprintable, ICloneable
    {
        public bool LoungeAccess;
        private decimal ServiceFee = 50;

        public VIPTicket(string movieName, decimal price, bool loungeAccess) : base(movieName)
        {
            LoungeAccess = loungeAccess;
            setPrice(price);
        }

        public object Clone()
        {
            return new VIPTicket(this.MovieName, this.Price, this.LoungeAccess)
            {
                IsBooked = this.IsBooked
            };
        }

        public void print()
        {
            Console.WriteLine($"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax} | Lounge: {(LoungeAccess ? "Yes" : "No")} | Service Fee: {ServiceFee} EGP | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override void setPrice(decimal price)
        {
            Price = LoungeAccess ? price + ServiceFee + 35 : price + ServiceFee;
        }
    }
}
