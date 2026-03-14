using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace bai11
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
            Console.WriteLine("Bai 11: Tim sinh vien co diem cao nhat");
            Console.WriteLine("======================================");

            List<Student> students = new List<Student>() {
                new Student{Id=1, Name="An", Score=8},
                new Student{Id=2, Name="Binh", Score=6},
                new Student{Id=3, Name="Chi", Score=9},
                new Student{Id=4, Name="Dung", Score=7}
            };

            // Cach lam: Sap xep diem giam dan roi lay phan tu dau tien
            var topStudent = students.OrderByDescending(s => s.Score).FirstOrDefault();

            if (topStudent != null)
            {
                Console.WriteLine("Sinh vien co diem cao nhat la:");
                Console.WriteLine("Ten: " + topStudent.Name + " | Diem: " + topStudent.Score);
            }
            // Ket qua mong doi: Chi - 9

            Console.ReadLine();
        }
    }
}