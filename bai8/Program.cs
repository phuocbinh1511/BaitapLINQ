using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace bai8
{
    // Khai bao lop Student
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
            Console.WriteLine("======================================");
            Console.WriteLine("Bai 8: Loc sinh vien co diem >= 8");
            Console.WriteLine("======================================");
            List<Student> students = new List<Student>() {
                new Student{Id=1, Name="An", Score=8},
                new Student{Id=2, Name="Binh", Score=6},
                new Student{Id=3, Name="Chi", Score=9},
                new Student{Id=4, Name="Dung", Score=7}
            };
            var studentGioi = students.Where(s => s.Score >= 8).ToList();

            Console.WriteLine("Danh sach sinh vien gioi (Diem >= 8):");
            foreach (var s in studentGioi)
            {
                Console.WriteLine("ID: " + s.Id + " | Ten: " + s.Name + " | Diem: " + s.Score);
            }
            // Ket qua mong doi: An (8) va Chi (9)

            Console.ReadLine();
        }
    }
}