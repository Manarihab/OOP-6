using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_6
{
    internal static class TicketExtender
    {
        public static void reciept(this Ticket ticket)
        {
            Console.WriteLine($" ========== RECEIPT ==========\r\n   Movie    : {ticket.MovieName}\r\n   Type     : {ticket.GetType().Name}\r\n   Price    : {ticket.Price}\r\n   Final    : {ticket.PriceAfterTax}\r\n   Status   : {(ticket.IsBooked? "Booked" : "Cancelled")}\r\n =============================");
        }
        public static decimal revenue(this Ticket[] tickets)
        {
            decimal totalRevenue = 0;
            foreach (var ticket in tickets)
            {
                totalRevenue += ticket.PriceAfterTax;
            }
            return totalRevenue;
        }
    }
}
