using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225437_TranThiYenLinh_Refactory19_ChangeValue_After
{
    class Order
    {
        public Customer Customer { get; private set; }

        // ✅ Dùng cùng một tham chiếu Customer
        public Order(string customerName)
        {
            Customer = Customer.GetNamed(customerName);
        }
    }
}
