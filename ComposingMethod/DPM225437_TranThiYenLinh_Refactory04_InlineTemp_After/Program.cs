using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DPM225513_BuiThanhNhan_refactoring01_InlineTemp_After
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

            // ✅ Xóa biến tạm finalPrice, thay trực tiếp biểu thức
            Console.WriteLine("Thành tiền: " + (quantity * price * (1 - discount)));

            Console.ReadLine();
        }
    }
}
