using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225437_TranThiYenLinh_Refactory18_CVTReference_After
{
    class Program
    {
        static void Main(string[] args)
        {
            var order1 = new Order("Alice");
            var order2 = new Order("Alice");
            var order3 = new Order("Bob");

            Console.WriteLine(order1.Customer == order2.Customer
                ? "✅ Cùng Customer (Alice)"
                : "❌ Khác Customer (Alice)");

            Console.WriteLine(order1.Customer == order3.Customer
                ? "❌ Cùng Customer (Bob)"
                : "✅ Khác Customer (Bob)");

            // Kết quả:
            // ✅ Cùng Customer (Alice)
            // ✅ Khác Customer (Bob)
        }
    }
}
