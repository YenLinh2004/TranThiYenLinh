using DPM225490_NguyenThiHuynhTran_Refactory14_HideDelegate_After;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory14_HideDelegate_After
{
    class Person
    {
        private Department department;

        public Person(Department department)
        {
            this.department = department;
        }

        // Ẩn delegate - Client không cần gọi đến Department nữa
        public string GetManager()
        {
            return department.GetManager();
        }
    }
}
