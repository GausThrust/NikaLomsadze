using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day_16.Exceptions
{
    public class InvalidATMOperationException : Exception
    {
        public InvalidATMOperationException(string message = "Please choose one of listed operations.") : base(message)
        {
        }
    }
}
