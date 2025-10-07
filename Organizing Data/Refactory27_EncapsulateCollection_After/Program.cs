using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory27_EncapsulateCollection_After
{
    class Program
    {
        static void Main(string[] args)
        {
            Course course = new Course();

            // Thêm sinh viên qua phương thức riêng → ✅ có kiểm soát
            course.AddStudent("Alice");
            course.AddStudent("Bob");

            // Không thể gán lại hoặc chỉnh sửa trực tiếp danh sách
            foreach (var s in course.Students)
                Console.WriteLine(s);

            // Xóa sinh viên qua phương thức riêng
            course.RemoveStudent("Alice");

            Console.WriteLine("\nAfter removing Alice:");
            foreach (var s in course.Students)
                Console.WriteLine(s);
        }
    }
}
