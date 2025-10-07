using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DPM225513_BuiThanhNhan_refactoring01_SplitTemporaryVariable_After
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

            // ✅ Tách thành 2 biến riêng biệt, mỗi biến có 1 ý nghĩa rõ ràng
            double perimeter = 2 * (height + width);
            Console.WriteLine("Chu vi hình chữ nhật: " + perimeter);

            double area = height * width;
            Console.WriteLine("Diện tích hình chữ nhật: " + area);

            Console.ReadLine();
        }
    }
}
