using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha3
{
    internal class UserService
    {
        public List<string> user = new List<string>();
        public void Registration(string username, string password)
        {
            user.Add("Огурцов");
            user.Add("LOL_user");
            user.Add("Retty");
            user.Add("VSB");


            foreach (string item in user) 
            {
                if (username == item) 
                {
                    throw new LoginAlreadyException($"Ошибка: данный пользователь {item} уже зарегистрирован!");
                }
            }

            if (password.Length < 6) 
            {
                throw new PasswordLenghtException($"Ошибка: пароль {password} слишком простой!");
            }

            user.Add(username);
            Console.WriteLine($"Зарегестрирован новый пользователь {username}");
        }
    }
}
