using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace bai13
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
            Console.WriteLine("Bai 13: Tim sinh vien dau tien co diem > 7");
            Console.WriteLine("======================================");

            List<Student> students = new List<Student>() {
                new Student{Id=1, Name="An", Score=8},
                new Student{Id=2, Name="Binh", Score=6},
                new Student{Id=3, Name="Chi", Score=9},
                new Student{Id=4, Name="Dung", Score=7}
            };

            var firstPass = students.FirstOrDefault(s => s.Score > 7);

            if (firstPass != null)
            {
                Console.WriteLine("Sinh vien dau tien tim thay la:");
                Console.WriteLine("ID: " + firstPass.Id + " | Ten: " + firstPass.Name + " | Diem: " + firstPass.Score);
            }
            else
            {
                Console.WriteLine("Khong tim thay sinh vien nao co diem > 7");
            }

            Console.ReadLine();
        }
    }
}