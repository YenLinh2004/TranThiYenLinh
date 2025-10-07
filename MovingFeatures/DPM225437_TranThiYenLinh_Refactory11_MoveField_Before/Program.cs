using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory11_MoveField_Before
{
    public class Program
    {
        public static void Main()
        {
            Customer cus = new Customer("Tran", 0.1);
            Order order = new Order(cus, 1000);
            Console.WriteLine("Before Refactor: " + order.GetDiscountedTotal());
        }
    }
}
