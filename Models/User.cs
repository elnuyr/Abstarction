using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractionTask.Models
{
    public class User : Account , IPerson
    {
        private static int _idCounter = 1;
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }

        private string _password 
        {
            get
            {
                return _password;
            }
            set
            {
                if(PasswordChecker(value))
                    _password = value;
                else
                    Console.WriteLine("Sifre yanlisdir");
            }
        }
        public User(string fullName ,string email , string password)
        {
            FullName = fullName;
            Email = email;
            Id = _idCounter++;
            _password = password;


            
        }

        public override bool PasswordChecker(string password)
        {
            if (password.Length < 8)
            {
                Console.WriteLine("Şifrə minimum 8 simvol olmalıdır!");
                return false;
            }
            if (!password.Any(char.IsUpper))
            {
                Console.WriteLine("Şifrə ən az 1 böyük hərf içerməlidir!");
                return false;
            }
            if (!password.Any(char.IsLower))
            {
                Console.WriteLine("Şifrə ən az 1 kiçik hərf içerməlidir!");
                return false;
            }
            if (!password.Any(char.IsDigit))
            {
                Console.WriteLine("Şifrə ən az 1 rəqəm içerməlidir!");
                return false;
            }
            return true;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Id : {Id}, FullName : {FullName}, Email : {Email}");
        }
    }
}
