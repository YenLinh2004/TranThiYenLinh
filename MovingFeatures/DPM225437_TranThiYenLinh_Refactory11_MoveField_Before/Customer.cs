using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory11_MoveField_Before
{
    public class Customer
    {
        public string Name { get; set; }
        public double DiscountRate { get; set; }  // ❌ Field này dùng sai chỗ

        public Customer(string name, double discountRate)
        {
            Name = name;
            DiscountRate = discountRate;
        }
    }
}
