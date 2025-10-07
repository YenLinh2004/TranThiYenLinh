using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory29_ReplaceWClass_After
{
    class Employee
    {
        private string name;
        private EmployeeType type;

        public Employee(string name, EmployeeType type)
        {
            this.name = name;
            this.type = type;
        }

        public void Display()
        {
            Console.WriteLine("Employee: " + name + ", Type: " + type);
        }
    }
}
