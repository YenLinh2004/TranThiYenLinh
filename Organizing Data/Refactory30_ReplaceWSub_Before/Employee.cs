using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory30_ReplaceWSub_Before
{
    class Employee
    {
        public static readonly int ENGINEER = 0;
        public static readonly int MANAGER = 1;
        public static readonly int SALESMAN = 2;

        private int type;

        public Employee(int type)
        {
            this.type = type;
        }

        public int GetTypeCode()
        {
            return type;
        }

        public double GetSalary()
        {
            switch (type)
            {
                case 0: return 4000.0;
                case 1: return 6000.0;
                case 2: return 5000.0;
                default: throw new Exception("Invalid employee type");
            }
        }
    }
}
