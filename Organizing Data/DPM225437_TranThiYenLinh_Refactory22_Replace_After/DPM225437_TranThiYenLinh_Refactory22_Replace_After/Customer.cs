using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225437_TranThiYenLinh_Refactory22_Replace_After
{
    class Customer
    {
        private string name;

        public Customer(string name)
        {
            this.name = name;
        }

        public string GetName()
        {
            return name;
        }

        public void SetName(string name)
        {
            this.name = name;
        }

        public void PrintWelcomeMessage()
        {
            Console.WriteLine("Xin chào, " + name + "!");
        }
    }
}
