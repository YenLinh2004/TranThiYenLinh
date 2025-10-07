using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225437_TranThiYenLinh_Refactory22_Replace_Before
{
    class Order
    {
        private string customer;

        public Order(string customer)
        {
            this.customer = customer;
        }

        public string GetCustomer()
        {
            return customer;
        }

        public void SetCustomer(string customer)
        {
            this.customer = customer;
        }
    }
}
