using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpDP02.Exceptions
{
    public class InvalidAgeException : Exception
    {
        public InvalidAgeException(int i_Age)
            : base($"Person with age of :{i_Age} is invalid") { }
    }
}