using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha4
{
    internal class Game
    {
        private int health = 100;

        public void Damg(int damg)
        {
            health -= damg;

            if (health <= 0)
            {
                health = 0;
                throw new Dmg($"Герой погиб, получив критический урон в {damg}, Здоровье (dead): {health}");
            }
            Console.WriteLine($"Урон прошёл, осталось здоровья {health}");
        }
    }
    public class Dmg : Exception
    {
        public Dmg(string msg): base(msg) { }
    }
}

   
