using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_16.Exceptions
{
    internal class InsufficientFundsException : InvalidAmountException
    {
        public InsufficientFundsException(string message = "Insufficient funds.") : base(message) { }
    }
}
