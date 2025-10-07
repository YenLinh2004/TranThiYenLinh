using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DPM225513_BuiThanhNhan_refactoring01_InlineTemp_Before
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            int quantity = 5;
            double price = 100_000;
            double discount = 0.1;

            // 💡 Biến tạm chỉ dùng 1 lần
            double finalPrice = quantity * price * (1 - discount);

            Console.WriteLine("Thành tiền: " + finalPrice);
            Console.ReadLine();
        }
    }
}
