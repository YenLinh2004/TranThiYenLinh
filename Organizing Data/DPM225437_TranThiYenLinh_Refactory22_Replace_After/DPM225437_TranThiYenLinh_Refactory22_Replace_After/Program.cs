using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225437_TranThiYenLinh_Refactory22_Replace_After
{
    class Program
    {
        static void Main(string[] args)
        {
            Customer c = new Customer("Nguyen Van A");
            Order order = new Order(c);

            Console.WriteLine("Customer: " + order.GetCustomer().GetName());
            order.GetCustomer().PrintWelcomeMessage();
        }
    }
}
