using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Worker.Exceptions;

namespace Worker.Models
{
    public abstract class Person
    {
        public int ID { get; set; }

        private string _name;

        public string Name 
        {
            get 
            {
                return _name;
            }
            set 
            {
                if (string.IsNullOrWhiteSpace(value)) 
                {
                    throw new NameEmptyException("Name connat be empty.");
                }
                if (value.Length < 3 || value.Length > 25) 
                {
                    throw new NameLengthException("Name must be between 3 and 25 characters.");
                }
                _name = value;
            }
        }
        public abstract void PrintInfo();
    }
}
