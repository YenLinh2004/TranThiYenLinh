using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DPM225513_BuiThanhNhan_refactoring01_ReplaceMethodwithMethodObject_After
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PriceCalculator calculator = new PriceCalculator(5, 20000, 0.1);
            double result = calculator.Compute();
            Console.WriteLine("Tổng giá sau giảm: " + result);
            Console.ReadLine();
        }
    }

    // ✅ Lớp Method Object tách riêng logic tính toán
    class PriceCalculator
    {
        private int _quantity;
        private double _itemPrice;
        private double _discountRate;

        public PriceCalculator(int quantity, double itemPrice, double discountRate)
        {
            _quantity = quantity;
            _itemPrice = itemPrice;
            _discountRate = discountRate;
        }

        public double Compute()
        {
            double basePrice = ComputeBasePrice();
            double discount = ComputeDiscount(basePrice);
            double shipping = ComputeShipping(basePrice);
            return basePrice - discount + shipping;
        }

        private double ComputeBasePrice()
        {
            return _quantity * _itemPrice;
        }

        private double ComputeDiscount(double basePrice)
        {
            return basePrice * _discountRate;
        }

        private double ComputeShipping(double basePrice)
        {
            return Math.Min(basePrice * 0.1, 100000);
        }
    }
}
