using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Worker.Exceptions
{
    internal class NameLengthException : Exception
    {
        public NameLengthException(string msg) : base(msg)
        {
        }
    }
}
