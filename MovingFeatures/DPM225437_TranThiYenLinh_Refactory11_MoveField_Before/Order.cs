using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory11_MoveField_Before
{
    public class Order
    {
        public Customer Customer { get; set; }
        public double Total { get; set; }

        public Order(Customer customer, double total)
        {
            Customer = customer;
            Total = total;
        }

        public double GetDiscountedTotal()
        {
            // Order đang dùng DiscountRate của Customer rất nhiều
            return Total - (Total * Customer.DiscountRate);
        }
    }
}
