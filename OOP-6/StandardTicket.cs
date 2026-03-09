using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_6
{
    internal class StandardTicket : Ticket, Iprintable, ICloneable
    {
        public string Seat;
        public StandardTicket(string movieName, decimal price,string seat):base(movieName)
        {
            Seat = seat;
            setPrice(price);
        }

        public object Clone()
        {
            return new StandardTicket(this.MovieName, this.Price, this.Seat)
            {
                IsBooked = this.IsBooked
            };
        }

        public void print()
        {
            Console.WriteLine($"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax} | Seat: {Seat} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override void setPrice(decimal price)
        {
            Price = price;
        }
    }
}
