using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225437_TranThiYenLinh_Refactory19_ChangeValue_After
{
    class Program
    {
        static void Main(string[] args)
        {
            Order order1 = new Order("Linh");
            Order order2 = new Order("Linh");

            Console.WriteLine("Hai đơn hàng có cùng khách hàng không?");
            Console.WriteLine(order1.Customer == order2.Customer
                ? "✅ Cùng một đối tượng Customer"
                : "❌ Khác đối tượng Customer"); // ✅ Kết quả: Cùng

            Console.ReadKey();
        }
    }
}
