using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DPM225513_BuiThanhNhan_refactoring01_ExtractVariable_After
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            string name = "Nguyen Van A";
            int quantity = 5;
            double price = 100_000;
            double discount = 0.1;

            // ✅ Tách biểu thức phức tạp thành biến dễ hiểu
            double totalPrice = quantity * price;
            double discountAmount = totalPrice * discount;
            double finalAmount = totalPrice - discountAmount;

            Console.WriteLine("Tổng tiền phải trả: " + finalAmount);
            Console.ReadLine();
        }
    }
}
