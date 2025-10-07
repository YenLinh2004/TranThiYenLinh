using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory27_EncapsulateCollection_Before
{
    class Program
    {
        static void Main(string[] args)
        {
            Course course = new Course();

            // Bên ngoài có thể tự gán lại toàn bộ danh sách → ❌ vi phạm encapsulation
            course.Students = new List<string> { "Alice", "Bob" };

            // Hoặc chỉnh sửa trực tiếp danh sách
            course.Students.Add("Charlie");

            foreach (var s in course.Students)
                Console.WriteLine(s);
        }
    }
}
