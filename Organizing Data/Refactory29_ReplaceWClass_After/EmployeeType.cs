using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory29_ReplaceWClass_After
{
    class EmployeeType
    {
        private string typeName;

        public static readonly EmployeeType ENGINEER = new EmployeeType("Engineer");
        public static readonly EmployeeType MANAGER = new EmployeeType("Manager");
        public static readonly EmployeeType SALESMAN = new EmployeeType("Salesman");

        private EmployeeType(string typeName)
        {
            this.typeName = typeName;
        }

        public override string ToString()
        {
            return typeName;
        }
    }
}