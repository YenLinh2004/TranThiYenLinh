using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225437_TranThiYenLinh_Refactory25_Change_After
{
    class Order
    {
        private string description;

        public Order(string description)
        {
            this.description = description;
        }

        public string GetDescription()
        {
            return description;
        }
    }
}
