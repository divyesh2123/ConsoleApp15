using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp15
{
    public class Person
    {
        public string firstName { get; set; }

        public string lastName { get; set; }

        public void Input()
        {
            Console.WriteLine("Pleae enter firstname");
            firstName = Console.ReadLine();

            Console.WriteLine("Pleae enter lastname");
            lastName = Console.ReadLine();
        }

        public void Output()
        {
            Console.WriteLine(firstName);
            Console.WriteLine(lastName);
           
        }
    }
}
