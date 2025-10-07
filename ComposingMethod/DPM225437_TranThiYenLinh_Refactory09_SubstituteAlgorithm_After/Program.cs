using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DPM225513_BuiThanhNhan_refactoring01_SubstituteAlgorithm_After
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] students = { "An", "Bình", "Chi", "Đạt" };
            string result = FoundStudent(students);
            Console.WriteLine(result);
            Console.ReadLine();
        }

        // ✅ Dùng thuật toán LINQ đơn giản hơn
        static string FoundStudent(string[] students)
        {
            string[] target = { "Chi", "Hùng", "Linh" };

            foreach (var name in target)
            {
                if (Array.Exists(students, s => s.Equals(name)))
                {
                    return "Đã tìm thấy: " + name;
                }
            }

            return "Không tìm thấy";
        }
    }
}
