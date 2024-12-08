using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_16.Exceptions
{
    internal class IBANDoesNotExistException : InvalidIBANException
    {
        public IBANDoesNotExistException(string? message = "IBAN doesn't exist.") : base(message)
        {
        }
    }
}
