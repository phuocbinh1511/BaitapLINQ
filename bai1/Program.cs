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
            // THÔNG TIN SINH VIÊN: [Tên của bạn] - [MSSV]
            Console.WriteLine("SV: Hà Phước Bình - MSSV: 2415053122203");
            Console.WriteLine("----------------------------------");

            // Khởi tạo Generic List
            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };

            // Sử dụng LINQ để lọc số chẵn (n % 2 == 0)
            var evenNumbers = numbers.Where(n => n % 2 == 0).ToList();

            // Hiển thị kết quả
            Console.WriteLine("Cac so chan trong danh sach la:");
            foreach (var num in evenNumbers)
            {
                Console.Write(num + " ");
            }

            Console.ReadLine();
        }
    }
}