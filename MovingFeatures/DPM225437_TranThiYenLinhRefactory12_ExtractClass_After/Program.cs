using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory12_ExtractClass_After
{
    public class Program
    {
        public static void Main()
        {
            ContactInfo contact = new ContactInfo("0123456789", "tran@gmail.com", "123 Nguyen Trai");
            Person p = new Person("Tran", contact);
            p.DisplayInfo();
        }
    }
}
