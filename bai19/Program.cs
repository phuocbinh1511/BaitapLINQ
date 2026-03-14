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
            Console.WriteLine("Bai 19: Tim so xuat hien nhieu nhat");
            Console.WriteLine("======================================");

            List<int> numbers = new List<int> { 1, 2, 3, 2, 4, 2, 5, 3, 3, 2 };

            var mostFrequent = numbers.GroupBy(n => n)
                                      .OrderByDescending(g => g.Count())
                                      .FirstOrDefault();

            Console.WriteLine("Danh sach: 1, 2, 3, 2, 4, 2, 5, 3, 3, 2");

            if (mostFrequent != null)
            {
                Console.WriteLine("So xuat hien nhieu nhat la: " + mostFrequent.Key);
                Console.WriteLine("So lan xuat hien: " + mostFrequent.Count());
            }
           

            Console.ReadLine();
        }
    }
}