using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_6
{
    internal class IMAXTicket : Ticket, Iprintable, ICloneable
    {
        public bool Is3D;
        public IMAXTicket(string movieName, decimal price, bool is3D) : base(movieName)
        {
            Is3D = is3D;
            setPrice(price);
        }

        public object Clone()
        {
            return new IMAXTicket(this.MovieName, this.Price, this.Is3D)
            {
                IsBooked = this.IsBooked
            };
        }

        public void print()
        {
            Console.WriteLine($"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax} | IMAX 3D: {(Is3D ? "Yes" : "No")} | Booked: {(IsBooked ? "Yes" : "No")} ");
        }

        public override void setPrice(decimal price)
        {
            Price = Is3D ? price + 30 : price;
        }
    }
}
