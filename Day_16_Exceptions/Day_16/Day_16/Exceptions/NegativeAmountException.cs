using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_16.Exceptions
{
    internal class NegativeAmountException : InvalidAmountException
    {
        public NegativeAmountException(string message = "Amount must be more than $0.") : base(message) { }
    }
}
