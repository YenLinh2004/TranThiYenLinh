using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory15_RemoveMiddle_After
{
    class Person
    {
        private Department department;

        public Person(Department department)
        {
            this.department = department;
        }

        // Cho phép truy cập trực tiếp Department
        public Department GetDepartment()
        {
            return department;
        }
    }
}
