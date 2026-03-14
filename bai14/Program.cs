using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace bai14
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
            Console.WriteLine("Bai 14: Kiem tra co sinh vien rot (Diem < 5) khong");
            Console.WriteLine("======================================");

            List<Student> students = new List<Student>() {
                new Student{Id=1, Name="An", Score=8},
                new Student{Id=2, Name="Binh", Score=6},
                new Student{Id=3, Name="Chi", Score=9},
                new Student{Id=4, Name="Dung", Score=7}
            };
            bool coSinhVienRot = students.Any(s => s.Score < 5);

            Console.WriteLine("Danh sach sinh vien: An(8), Binh(6), Chi(9), Dung(7)");

            if (coSinhVienRot)
            {
                Console.WriteLine("Ket qua: Co sinh vien rot trong danh sach.");
            }
            else
            {
                Console.WriteLine("Ket qua: Khong co sinh vien nao rot.");
            }
            Console.ReadLine();
        }
    }
}