using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory14_HideDelegate_Before
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Department dept = new Department("Mr. John");
            Person person = new Person(dept);

            // Client phải gọi đến Department qua Person
            Console.WriteLine("Manager: " + person.GetDepartment().GetManager());
        }
    }
}
