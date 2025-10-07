using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory15_RemoveMiddle_Before
{
    class Person
    {
        private Department department;

        public Person(Department department)
        {
            this.department = department;
        }

        // Phương thức này chỉ chuyển tiếp, không làm gì thêm
        public string GetManager()
        {
            return department.GetManager();
        }
    }
}
