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
            Console.WriteLine("Bai 15: Loai bo phan tu trung lap (Distinct)");
            Console.WriteLine("======================================");
            List<int> numbers = new List<int> { 1, 2, 2, 3, 4, 4, 5 };
            var distinctNumbers = numbers.Distinct().ToList();

            Console.WriteLine("Danh sach ban dau: 1, 2, 2, 3, 4, 4, 5");
            Console.WriteLine("Danh sach sau khi loai bo so trung:");

            foreach (var n in distinctNumbers)
            {
                Console.Write(n + " ");
            }

            Console.ReadLine();
        }
    }
}