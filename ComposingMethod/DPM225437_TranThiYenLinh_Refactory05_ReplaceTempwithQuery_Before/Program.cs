using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DPM225513_BuiThanhNhan_refactoring01_ReplaceTempwithQuery_Before
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            int quantity = 8;
            double itemPrice = 120_000;

            // 🧨 Biến tạm lưu kết quả tạm
            double basePrice = quantity * itemPrice;

            // Tính giảm giá dựa theo basePrice
            double discountFactor;
            if (basePrice > 1_000_000)
                discountFactor = 0.95;
            else
                discountFactor = 0.98;

            Console.WriteLine("Thành tiền sau giảm giá: " + basePrice * discountFactor);
            Console.ReadLine();
        }
    }
}
