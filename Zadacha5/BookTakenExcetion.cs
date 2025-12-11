using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha5
{
    internal class BookTakenExcetion: Exception
    {
        public BookTakenExcetion(string message): base (message)
        {

        }
    }
}
