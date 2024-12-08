using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_16.Exceptions
{
    internal class InvalidIBANException : Exception
    {
        public InvalidIBANException(string? message = "Invalid IBAN operation.") : base(message)
        {
        }

        public InvalidIBANException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
