using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory15_RemoveMiddle_Before
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Department dept = new Department("Mr. John");
            Person person = new Person(dept);

            // Client gọi qua Person, nhưng thật ra chỉ để truy cập Department
            Console.WriteLine("Manager: " + person.GetManager());
        }
    }
}
