using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DPM225513_BuiThanhNhan_refactoring01_SubstituteAlgorithm_Before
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

        // ⚠️ Thuật toán tìm thủ công, dài dòng
        static string FoundStudent(string[] students)
        {
            string[] target = { "Chi", "Hùng", "Linh" };

            for (int i = 0; i < students.Length; i++)
            {
                for (int j = 0; j < target.Length; j++)
                {
                    if (students[i].Equals(target[j]))
                    {
                        return "Đã tìm thấy: " + students[i];
                    }
                }
            }
            return "Không tìm thấy";
        }
    }
}
