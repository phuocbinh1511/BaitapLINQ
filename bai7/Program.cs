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
            Console.WriteLine("Bài 7: Kiểm tra sự tồn tại của số > 10 (Any)");
            Console.WriteLine("======================================");
            List<int> numbers = new List<int> { 1, 3, 5, 7, 9 };

          
            bool hasGreaterThanten = numbers.Any(n => n > 10);

            Console.WriteLine("Danh sách: 1, 3, 5, 7, 9");
            Console.WriteLine($"Có số nào lớn hơn 10 không? {hasGreaterThanten}");

           
            numbers.Add(15);
            bool hasGreaterThantenNow = numbers.Any(n => n > 10);

            Console.WriteLine("\nSau khi thêm số 15 vào danh sách:");
            Console.WriteLine($"Có số nào lớn hơn 10 không? {hasGreaterThantenNow}");

            Console.ReadLine();
        }
    }
}