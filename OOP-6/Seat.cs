using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_6
{
    internal struct Seat
    {
        public char Row;
        public int Number;

        public Seat(char r, int n)
        {
            Row = r;
            Number = n;
        }
    }
}
