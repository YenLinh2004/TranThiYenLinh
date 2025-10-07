using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory13_InlineClass_Before
{
    public class Program
    {
        public static void Main()
        {
            Address addr = new Address("123 Nguyen Trai", "HCM");
            Person p = new Person("Tran", addr);
            p.DisplayInfo();
        }
    }
}
