using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory12_ExtractClass_After
{
    public class Person
    {
        public string Name { get; set; }
        public ContactInfo Contact { get; set; } // ✅ Gộp lại trong class mới

        public Person(string name, ContactInfo contact)
        {
            Name = name;
            Contact = contact;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}");
            Contact.DisplayContact();
        }
    }
}
