using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DPM225513_BuiThanhNhan_refactoring01_Inline_Method_After
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            int numberOfLateDeliveries = 6;

            // ✅ Đưa trực tiếp logic của getRating() vào đây
            int charge = (numberOfLateDeliveries > 5) ? 2 : 1;

            Console.WriteLine("Customer rating: " + charge);
            Console.ReadLine();
        }
    }
}
