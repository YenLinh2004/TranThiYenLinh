using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory12_ExtractClass_After
{
    public class ContactInfo
    {
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }

        public ContactInfo(string phone, string email, string address)
        {
            PhoneNumber = phone;
            Email = email;
            Address = address;
        }

        public void DisplayContact()
        {
            Console.WriteLine($"Phone: {PhoneNumber}");
            Console.WriteLine($"Email: {Email}");
            Console.WriteLine($"Address: {Address}");
        }
    }
}
