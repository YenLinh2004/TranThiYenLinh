using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DPM225513_BuiThanhNhan_refactoring01_RemoveAssignmentstoParameters_Before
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

        // ⚠️ Hàm này thay đổi tham số truyền vào (bad practice)
        static double ApplyDiscount(double price, double discount)
        {
            if (price > 50_000)
            {
                discount = 0.2; // 🚫 gán lại giá trị cho parameter
            }
            return price - (price * discount);
        }
    }
}
