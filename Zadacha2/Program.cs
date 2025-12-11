using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            OnlineShop onlineShop = new OnlineShop();
            try
            {
                onlineShop.Buy("Iphone", 2);

            }
            catch (NET ex) 
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
