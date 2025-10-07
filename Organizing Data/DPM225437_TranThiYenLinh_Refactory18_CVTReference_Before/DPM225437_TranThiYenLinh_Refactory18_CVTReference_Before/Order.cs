using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225437_TranThiYenLinh_Refactory18_CVTReference_Before
{
    class Order
    {
        public Customer Customer { get; private set; }

        public Order(string customerName)
        {
            Customer = new Customer(customerName);
        }
    }
}
