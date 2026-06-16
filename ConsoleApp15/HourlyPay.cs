using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp15
{
    public class HourlyPay: Person
    {
        public int numberOfHours { get; set; }

        public int perhourPay { get; set; }

        public void Input()
        {
            base.Input();
            
            Console.WriteLine("Please Enter Number of Hours");
            numberOfHours = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Please Enter perhourPay");
            perhourPay = Convert.ToInt32(Console.ReadLine());

        }


        public void CalculateSalary()
        {
            base.Output();
            Console.WriteLine("salary" + numberOfHours * perhourPay);

        }
    }
}
