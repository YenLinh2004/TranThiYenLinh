using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory15_RemoveMiddle_Before
{
    class Department
    {
        private string manager;

        public Department(string manager)
        {
            this.manager = manager;
        }

        public string GetManager()
        {
            return manager;
        }
    }

}
