using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refactory27_EncapsulateCollection_After
{
    class Course
    {
        private readonly List<string> students = new List<string>();

        // Getter trả về ReadOnlyCollection để không cho sửa từ bên ngoài
        public ReadOnlyCollection<string> Students
        {
            get { return students.AsReadOnly(); }
        }

        // Thêm phương thức riêng để quản lý dữ liệu
        public void AddStudent(string name)
        {
            students.Add(name);
        }

        public void RemoveStudent(string name)
        {
            students.Remove(name);
        }
    }
}
