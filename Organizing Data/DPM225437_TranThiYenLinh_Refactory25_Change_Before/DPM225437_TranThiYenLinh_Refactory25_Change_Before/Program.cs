using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225437_TranThiYenLinh_Refactory25_Change_Before
{
    class Program
    {
        static void Main(string[] args)
        {
            Customer customer = new Customer("Nguyen Van A");

            Order order1 = new Order("Order #1");
            Order order2 = new Order("Order #2");

            customer.AddOrder(order1);
            customer.AddOrder(order2);

            customer.PrintOrders();

            Console.WriteLine();
            order1.PrintCustomer();
            order2.PrintCustomer();
        }
    }
}
