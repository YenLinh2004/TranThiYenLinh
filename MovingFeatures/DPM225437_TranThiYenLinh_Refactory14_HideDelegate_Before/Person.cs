using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory14_HideDelegate_Before
{
    class Person
    {
        private Department department;

        public Person(Department department)
        {
            this.department = department;
        }

        public Department GetDepartment()
        {
            return department;
        }
    }

}
