using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace OOP_6
{
    internal partial class Cinema : Iprintable
    {
        public string CinemaName;
        Projector projector = new Projector();
        private Ticket?[] _tickets = new Ticket[20];
        public Cinema(string name)
        {
            CinemaName = name;
        }
        public Ticket? this[int index]
        {
            get
            {
                if (index >= 0 && index < _tickets.Length)
                    return _tickets[index];
                return null;
            }
            set
            {
                if (index >= 0 && index < _tickets.Length)
                    _tickets[index] = value;
            }
        }
        public Ticket? this[string name]
        {
            get
            {
                foreach (var ticket in _tickets)
                {
                    if (ticket?.MovieName == name) return ticket;
                }
                return null;
            }
        }
        public bool AddTicket(Ticket t)
        {
            for (int i = 0; i < _tickets.Length; i++)
            {
                if (_tickets[i] == null)
                {
                    _tickets[i] = t;
                    return true;
                }
            }
            return false;
        }
        public void OpenCinema()
        {
            Console.WriteLine("====== Cinema Opened ======");
            projector.Start();
        }
        public void CloseCinema()
        {
            Console.WriteLine("====== Cinema Closed ======");
            projector.Stop();
        }
        
    }
}
