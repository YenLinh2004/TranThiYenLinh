using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225437_TranThiYenLinh_Refactory24_Change_Before
{
    class Program
    {
        static void Main(string[] args)
        {
            Customer customer = new Customer("Nguyen Van A");
            customer.AddOrder(new Order("Order #1"));
            customer.AddOrder(new Order("Order #2"));

            customer.PrintOrders();
        }
    }
}
