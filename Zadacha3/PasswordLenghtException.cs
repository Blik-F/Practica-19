using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha3
{
    internal class PasswordLenghtException: Exception
    {
        public PasswordLenghtException(string message): base(message) 
        {

        }
    }
}
