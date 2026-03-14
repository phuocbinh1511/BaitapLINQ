using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace bai10
{
    class Student
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Score { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("SV: Hà Phước Bình - MSSV: 2415053122203");
            Console.WriteLine("Bai 10: Sap xep sinh vien theo diem giam dan");
            Console.WriteLine("======================================");

            List<Student> students = new List<Student>() {
                new Student{Id=1, Name="An", Score=8},
                new Student{Id=2, Name="Binh", Score=6},
                new Student{Id=3, Name="Chi", Score=9},
                new Student{Id=4, Name="Dung", Score=7}
            };

            var sortedStudents = students.OrderByDescending(s => s.Score).ToList();

            Console.WriteLine("Danh sach sinh vien sau khi sap xep (Diem cao den thap):");
            foreach (var s in sortedStudents)
            {
                Console.WriteLine("Diem: " + s.Score + " | Ten: " + s.Name + " | ID: " + s.Id);
            }

            Console.ReadLine();
        }
    }
}