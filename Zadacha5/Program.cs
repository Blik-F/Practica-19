using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Libary libary = new Libary();
            try
            {
                libary.TakeBook("Мертвые души", "Петр");
            }
            catch (BookTakenExcetion ex1)
            {
                Console.WriteLine(ex1.Message);
            }
        }
    }
}
