using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_16.Exceptions
{
    internal class InvalidAmountException : Exception
    {
        public InvalidAmountException(string? message = "There was a problem with provided amount.") : base(message)
        {
        }

        public InvalidAmountException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
