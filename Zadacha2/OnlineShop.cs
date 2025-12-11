using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha2
{
    internal class OnlineShop
    {
        public Dictionary<string, int> Tovar = new Dictionary<string, int>()
        {
            { "Iphone", 0 },
            { "Poco", 100 }
        };

        public void Buy(string name, int col)
        {
            Console.WriteLine($"Покупаем {name} - {col} шт.");
            if (!Tovar.ContainsKey(name) && Tovar[name] < col)
            {
                Console.WriteLine("Покупка успешна!");
                Tovar[name] -= col;
            }
            else 
            {
                throw new NET($"Товара {name} закончился! Осталось: {Tovar[name]}");
            }
        }

    } 
    public class NET : Exception
    {
        public NET(string mess) : base(mess) { }
    }
}   
