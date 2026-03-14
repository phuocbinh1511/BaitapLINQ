using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace GenericCollectionAssignment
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
            Console.WriteLine("Bai 17: Tinh diem trung binh (Average)");
            Console.WriteLine("======================================");
            List<Student> students = new List<Student>() {
                new Student{Id=1, Name="An", Score=8},
                new Student{Id=2, Name="Binh", Score=6},
                new Student{Id=3, Name="Chi", Score=9},
                new Student{Id=4, Name="Dung", Score=7}
            };
            double diemTrungBinh = students.Average(s => s.Score);
            Console.WriteLine("Danh sach diem: 8, 6, 9, 7");
            Console.WriteLine("Diem trung binh cua tat ca sinh vien la: " + diemTrungBinh);
            Console.ReadLine();
        }
    }
}