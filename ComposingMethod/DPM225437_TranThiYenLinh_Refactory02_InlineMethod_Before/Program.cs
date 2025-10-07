using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DPM225513_BuiThanhNhan_refactoring01_InlineMethod_Before
{
    static class Program
    {
        static void Main(string[] args)
        {
            int numberOfLateDeliveries = 6;
            int charge = getRating(numberOfLateDeliveries);
            Console.WriteLine("Customer rating: " + charge);
            Console.ReadLine();
        }

        // 🔹 Hàm này đơn giản, chỉ là trung gian => sẽ được inline sau
        static int getRating(int numberOfLateDeliveries)
        {
            return (numberOfLateDeliveries > 5) ? 2 : 1;
        }
    }
}
