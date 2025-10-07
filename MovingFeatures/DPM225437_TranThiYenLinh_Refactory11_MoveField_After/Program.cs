using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory11_MoveField_After
{
    public class Program
    {
        public static void Main()
        {
            Customer cus = new Customer("Tran");
            Order order = new Order(cus, 1000, 0.1);
            Console.WriteLine("After Refactor: " + order.GetDiscountedTotal());
        }
    }
}
