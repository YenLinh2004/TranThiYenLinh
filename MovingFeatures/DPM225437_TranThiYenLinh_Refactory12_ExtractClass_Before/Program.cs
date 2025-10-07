using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory12_ExtractClass_Before
{
    public class Program
    {
        public static void Main()
        {
            Person p = new Person("Tran", "0123456789", "tran@gmail.com", "123 Nguyen Trai");
            p.DisplayInfo();
        }
    }
}
