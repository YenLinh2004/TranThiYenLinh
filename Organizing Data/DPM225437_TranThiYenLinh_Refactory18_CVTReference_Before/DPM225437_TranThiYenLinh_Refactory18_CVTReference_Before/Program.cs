using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225437_TranThiYenLinh_Refactory18_CVTReference_Before
{
    class Program
    {
        static void Main(string[] args)
        {
            var order1 = new Order("Alice");
            var order2 = new Order("Alice");

            Console.WriteLine(order1.Customer == order2.Customer
                ? "Cùng Customer (tham chiếu)"
                : "Khác Customer (bản sao)");

        }
    }
}
