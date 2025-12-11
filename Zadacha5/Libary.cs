using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha5
{
    internal class Libary
    {
        public Dictionary<string, string> libary = new Dictionary<string, string>();

        public void TakeBook(string bookName, string reader)
        {
            libary.Add("Война и мир", "Анна");
            libary.Add("Мертвые души", "");
            libary.Add("Муму", "Олег");
            libary.Add("Преступление и наказание", "Петр");

            if (!libary.ContainsKey(bookName) && libary[bookName] != "")
            {
                throw new BookTakenExcetion($"Книга уже взята! Читатель {libary[bookName]}!");
            }
            else
            {
                Console.WriteLine($"Книга {bookName} успешно взята читателем {reader}.");
                libary[bookName] = reader;
            }
        }
    }
}
