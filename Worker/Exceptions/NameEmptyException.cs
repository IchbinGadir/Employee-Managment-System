using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Worker.Exceptions
{
    public class NameEmptyException : Exception
    {
        public NameEmptyException(string msg) : base(msg)
        {
        }
    }
}
