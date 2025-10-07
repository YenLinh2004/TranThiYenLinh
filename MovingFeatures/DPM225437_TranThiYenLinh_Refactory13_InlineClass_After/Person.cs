using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DPM225490_NguyenThiHuynhTran_Refactory13_InlineClass_After
{
    public class Person
    {
        public string Name { get; set; }

        // ✅ Move các field từ Address vào đây
        public string Street { get; set; }
        public string City { get; set; }

        public Person(string name, string street, string city)
        {
            Name = name;
            Street = street;
            City = city;
        }

        // ✅ Move method GetFullAddress() vào Person
        public string GetFullAddress()
        {
            return Street + ", " + City;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Address: {GetFullAddress()}");
        }
    }
}
