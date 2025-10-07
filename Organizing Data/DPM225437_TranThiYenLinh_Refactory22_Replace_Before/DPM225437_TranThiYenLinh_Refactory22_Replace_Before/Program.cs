using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225437_TranThiYenLinh_Refactory22_Replace_Before
{
    class Program
    {
        static void Main(string[] args)
        {
            Order order = new Order("Nguyen Van A");
            Console.WriteLine("Customer: " + order.GetCustomer());
        }
    }
}
