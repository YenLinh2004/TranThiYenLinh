using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225437_TranThiYenLinh_Refactory19_Reference_Before
{
    public class Order
    {
        public Customer Customer { get; private set; }

        // ❌ Mỗi Order tạo ra một Customer mới (dù trùng tên)
        public Order(string customerName)
        {
            Customer = new Customer(customerName);
        }
    }
}
