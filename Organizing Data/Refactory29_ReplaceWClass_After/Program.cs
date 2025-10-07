using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory29_ReplaceWClass_After
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee e1 = new Employee("Alice", EmployeeType.ENGINEER);
            Employee e2 = new Employee("Bob", EmployeeType.MANAGER);

            e1.Display();
            e2.Display();
        }
    }
}
