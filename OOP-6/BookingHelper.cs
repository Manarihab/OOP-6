using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_6
{
    internal static class BookingHelper
    {
        private static int counter;
        public static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
        {
            double total = numberOfTickets * pricePerTicket;
            if (numberOfTickets >= 5)
                return total - total * 0.10;
            return total;

        }
        public static string GenerateBookingReference()
        {
            counter++;
            return $"BK-{counter}";
        }

        public static void print(Iprintable[] iprintable)
        {
            foreach (var item in iprintable)
            {
                item.print();
            }
        }
    }
}
