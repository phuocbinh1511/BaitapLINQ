using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace bai18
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
            Console.WriteLine("Bai 18: Nhom sinh vien theo xep loai (GroupBy)");
            Console.WriteLine("======================================");

            List<Student> students = new List<Student>() {
                new Student{Id=1, Name="An", Score=8},
                new Student{Id=2, Name="Binh", Score=6},
                new Student{Id=3, Name="Chi", Score=9},
                new Student{Id=4, Name="Dung", Score=7},
                new Student{Id=5, Name="Giang", Score=4}
            };
            var groupedStudents = students.GroupBy(s => {
                if (s.Score >= 8) return "Gioi";
                if (s.Score >= 6) return "Kha";
                return "Trung binh";
            });
            foreach (var group in groupedStudents)
            {
                Console.WriteLine("\nNhom Xep Loai: " + group.Key);
                foreach (var s in group)
                {
                    Console.WriteLine(" - " + s.Name + " (" + s.Score + " diem)");
                }
            }
            Console.ReadLine();
        }
    }
}