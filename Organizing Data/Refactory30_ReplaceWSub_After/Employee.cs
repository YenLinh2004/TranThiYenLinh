using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory30_ReplaceWSub_After
{
    abstract class Employee
    {
        public abstract double GetSalary();

        // Factory method để tạo đúng loại nhân viên
        public static Employee Create(string type)
        {
            switch (type)
            {
                case "Engineer": return new Engineer();
                case "Manager": return new Manager();
                case "Salesman": return new Salesman();
                default: throw new Exception("Unknown employee type");
            }
        }
    }
}
