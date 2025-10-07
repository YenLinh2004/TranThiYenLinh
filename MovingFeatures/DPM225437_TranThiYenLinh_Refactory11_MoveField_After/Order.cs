using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory11_MoveField_After
{
    public class Order
    {
        public Customer Customer { get; set; }
        public double Total { get; set; }

        // ✅ Đã move field sang đúng nơi nó thuộc về
        public double DiscountRate { get; set; }

        public Order(Customer customer, double total, double discountRate)
        {
            Customer = customer;
            Total = total;
            DiscountRate = discountRate;
        }

        public double GetDiscountedTotal()
        {
            return Total - (Total * DiscountRate);
        }
    }
}
