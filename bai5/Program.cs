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
            Console.WriteLine("SV: Hà Phước Bình - MSSV: 2415053122203");
            Console.WriteLine("Bài 5: Bình phương các số trong danh sách");
            Console.WriteLine("======================================");

            // Danh sách số nguyên ban đầu
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

            // Sử dụng LINQ Select để tính bình phương (n * n)
            var squares = numbers.Select(n => n * n).ToList();

            Console.WriteLine("Danh sách ban đầu: 1, 2, 3, 4, 5");
            Console.WriteLine("Danh sách sau khi bình phương:");
            foreach (var n in squares)
            {
                Console.Write(n + " ");
            }
            // Kết quả mong đợi: 1 4 9 16 25

            Console.ReadLine();
        }
    }
}