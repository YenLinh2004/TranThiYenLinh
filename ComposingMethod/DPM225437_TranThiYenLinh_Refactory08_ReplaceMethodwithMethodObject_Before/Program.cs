using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DPM225513_BuiThanhNhan_refactoring01_ReplaceMethodwithMethodObject_Before
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double result = new Program().ComputePrice(5, 20000, 0.1);
            Console.WriteLine("Tổng giá sau giảm: " + result);
            Console.ReadLine();
        }

        // ⚠️ Hàm dài, có nhiều biến phụ thuộc
        public double ComputePrice(int quantity, double itemPrice, double discountRate)
        {
            double basePrice = quantity * itemPrice;
            double discount = basePrice * discountRate;
            double shipping = Math.Min(basePrice * 0.1, 100000);
            double total = basePrice - discount + shipping;
            return total;
        }
    }
}
