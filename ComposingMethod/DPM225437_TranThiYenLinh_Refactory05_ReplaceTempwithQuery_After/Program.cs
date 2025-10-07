using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DPM225513_BuiThanhNhan_refactoring01_ReplaceTempwithQuery_After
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

            // ✅ Không dùng biến tạm basePrice nữa, thay bằng hàm getBasePrice()
            Console.WriteLine("Thành tiền sau giảm giá: " + getBasePrice(quantity, itemPrice) * getDiscountFactor(quantity, itemPrice));
            Console.ReadLine();
        }

        // 👉 Hàm thay cho biến basePrice
        static double getBasePrice(int quantity, double itemPrice)
        {
            return quantity * itemPrice;
        }

        // 👉 Hàm tính discountFactor dựa trên basePrice
        static double getDiscountFactor(int quantity, double itemPrice)
        {
            return (getBasePrice(quantity, itemPrice) > 1_000_000) ? 0.95 : 0.98;
        }
    }
}
