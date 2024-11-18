using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_10
{
    public class Home
    {
        public string Address { get; private set; }
        public string City { get; private set; }
        public Home(string address, string city)
        {
            this.Address = address;
            this.City = city;
        }
    }
}
