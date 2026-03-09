
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_6
{
    internal partial class Cinema : Iprintable
    {
        public void print()
        {
            Console.WriteLine("====== All Tickets (from Cinema.dev) ======");
            foreach (var ticket in _tickets)
            {
                if (ticket != null)
                    ticket.PrintTicket();
            }
        }
    }
}
