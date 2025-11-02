using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AbstractionTask.Models
{
    public class Student : IPerson
    {
        private static int idCounter = 1;
        public int Id { get; set; }
        public string FullName { get; set; }

        public int Point { get; set; }

        public Student(string fullName , int point, double studPoint)
        {
            FullName = fullName;
            Point = point;
            Id = idCounter++;

            
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Id : {Id}, FullName : {FullName}, Point : {Point}");
        }
    }
}
