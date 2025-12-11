using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha1
{
    internal class NotMoney: Exception
    {
        public NotMoney(string message) :base(message)
        {

        }

    }
}
