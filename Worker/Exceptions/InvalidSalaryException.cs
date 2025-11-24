using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Worker.Exceptions
{
    public class InvalidSalaryException : Exception
    {
        public InvalidSalaryException(string msg) : base(msg)
        {
        }
    }
}
