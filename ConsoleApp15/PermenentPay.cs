using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp15
{
    public class PermenentPay:Person
    {
      public int basicPay { get; set; }

       public void Input()
        {
            base.Input();
            Console.WriteLine("Please enter basicpay");
            basicPay= Convert.ToInt32(Console.ReadLine());
        }

        public void output()
        {
            base.Output();
            Console.WriteLine("basic pay"+ basicPay);
        }
    }
}
