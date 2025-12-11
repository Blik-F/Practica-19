using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Bancomat bank1 = new Bancomat(1000, "123");
            try
            {
                bank1.Pay();
            }
            catch (NotMoney ex1) 
            {
                Console.WriteLine(ex1.Message);
            }
            catch (WrongPinExzeption ex2)
            {
                Console.WriteLine(ex2.Message);
            }
        }
    }
}
