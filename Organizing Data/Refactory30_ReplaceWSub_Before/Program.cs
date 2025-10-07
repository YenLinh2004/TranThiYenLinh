using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory30_ReplaceWSub_Before
{
    class Program
    {
        static void Main(string[] args)
        {
            Employee e1 = new Employee(Employee.ENGINEER);
            Employee e2 = new Employee(Employee.MANAGER);

            Console.WriteLine("Engineer salary: " + e1.GetSalary());
            Console.WriteLine("Manager salary: " + e2.GetSalary());
        }
    }
}
