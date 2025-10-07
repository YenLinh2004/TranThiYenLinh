using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DPM225513_BuiThanhNhan_refactoring01_RemoveAssignmentstoParameters_After
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            double price = 100_000;
            double discount = 0.1;

            double result = ApplyDiscount(price, discount);
            Console.WriteLine("Giá sau giảm: " + result);
            Console.ReadLine();
        }

        // ✅ Không gán lại tham số, dùng biến cục bộ thay thế
        static double ApplyDiscount(double price, double discount)
        {
            double finalDiscount = discount;

            if (price > 50_000)
            {
                finalDiscount = 0.2; // chỉ thay biến cục bộ
            }

            return price - (price * finalDiscount);
        }
    }
}
