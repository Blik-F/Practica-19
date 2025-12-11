using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha1
{
    internal class WrongPinExzeption: Exception
    {
        public WrongPinExzeption(string message): base(message)
        {

        }
    }
}
