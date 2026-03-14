using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace bai20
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
            Console.WriteLine("Bai 20: Lay Top 3 sinh vien diem cao nhat");
            Console.WriteLine("======================================");

            List<Student> students = new List<Student>() {
                new Student{Id=1, Name="An", Score=8},
                new Student{Id=2, Name="Binh", Score=6},
                new Student{Id=3, Name="Chi", Score=9},
                new Student{Id=4, Name="Dung", Score=7},
                new Student{Id=5, Name="Giang", Score=8.5},
                new Student{Id=6, Name="Huong", Score=5.5}
            };
            var top3Students = students.OrderByDescending(s => s.Score).Take(3).ToList();

            Console.WriteLine("Danh sach Top 3 sinh vien xuat sac:");
            int rank = 1;
            foreach (var s in top3Students)
            {
                Console.WriteLine(rank + ". " + s.Name + " | Diem: " + s.Score);
                rank++;
            }
            Console.ReadLine();
        }
    }
}