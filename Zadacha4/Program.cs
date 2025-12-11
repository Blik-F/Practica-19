using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Game game = new Game();

            try
            {
                game.Damg(150);
            }
            catch(Dmg ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
