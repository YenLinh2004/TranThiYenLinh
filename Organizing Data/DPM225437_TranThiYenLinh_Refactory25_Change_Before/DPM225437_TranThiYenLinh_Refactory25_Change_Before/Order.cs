using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225437_TranThiYenLinh_Refactory25_Change_Before
{
    class Order
    {
        private string description;
        private Customer customer;

        public Order(string description)
        {
            this.description = description;
        }

        public string GetDescription()
        {
            return description;
        }

        public void SetCustomer(Customer customer)
        {
            this.customer = customer;
        }

        public Customer GetCustomer()
        {
            return customer;
        }

        public void PrintCustomer()
        {
            Console.WriteLine("Order: " + description + " belongs to " + customer.GetName());
        }
    }
}
