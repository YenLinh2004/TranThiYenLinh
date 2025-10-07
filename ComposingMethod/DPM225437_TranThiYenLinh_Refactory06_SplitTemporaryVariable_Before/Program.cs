using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DPM225513_BuiThanhNhan_refactoring01_SplitTemporaryVariable_Before
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            double height = 10;
            double width = 5;
            double temp = 2 * (height + width); // 🔸 temp dùng cho chu vi
            Console.WriteLine("Chu vi hình chữ nhật: " + temp);

            temp = height * width; // 🔸 Sau đó temp lại được dùng cho diện tích
            Console.WriteLine("Diện tích hình chữ nhật: " + temp);

            Console.ReadLine();
        }
    }
}
