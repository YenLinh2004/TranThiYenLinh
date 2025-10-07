using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225437_TranThiYenLinh_Refactory24_Change_After
{
    class Customer
    {
        private string name;
        private List<Order> orders = new List<Order>();

        public Customer(string name)
        {
            this.name = name;
        }

        public void AddOrder(Order order)
        {
            orders.Add(order);
            order.SetCustomer(this); // liên kết 2 chiều
        }

        public string GetName()
        {
            return name;
        }

        public void PrintOrders()
        {
            Console.WriteLine("Customer: " + name);
            foreach (Order order in orders)
            {
                Console.WriteLine(" - " + order.GetDescription());
            }
        }
    }
}
