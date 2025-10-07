using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory29_ReplaceWClass_Before
{
    class Employee
    {
        private string name;
        private int type; // 0 = Engineer, 1 = Manager, 2 = Salesman

        public Employee(string name, int type)
        {
            this.name = name;
            this.type = type;
        }

        public int GetTypeCode()
        {
            return type;
        }

        public string GetName()
        {
            return name;
        }

        public void Display()
        {
            Console.WriteLine("Employee: " + name + ", Type: " + type);
        }
    }
}
