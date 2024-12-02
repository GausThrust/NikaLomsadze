using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_16.Exceptions
{
    internal class InvalidFormatException : InvalidAmountException
    {
        public InvalidFormatException(string message = "Please provide amount in numbers.") : base(message) { }
    }
}

