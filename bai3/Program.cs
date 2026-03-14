using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericCollectionAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // THÔNG TIN SINH VIÊN
            Console.WriteLine("SV: Hà Phước Bình - MSSV: 2415053122203");
            Console.WriteLine("Bài 3: Sắp xếp danh sách tăng dần");
            Console.WriteLine("======================================");

            // Danh sách số nguyên ban đầu
            List<int> numbers = new List<int> { 5, 1, 8, 3, 2, 7, 4, 6 };

            // Sử dụng LINQ OrderBy để sắp xếp tăng dần
            var sortedNumbers = numbers.OrderBy(n => n).ToList();

            Console.WriteLine("Danh sách sau khi sắp xếp tăng dần:");
            foreach (var n in sortedNumbers)
            {
                Console.Write(n + " ");
            }
            // Kết quả mong đợi: 1 2 3 4 5 6 7 8

            Console.ReadLine();
        }
    }
}