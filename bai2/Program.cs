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
            Console.WriteLine("Bai 2: Loc cac so lon hon 5");
            Console.WriteLine("----------------------------------");

            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };

            // Sử dụng LINQ để lọc các số > 5
            var result = numbers.Where(n => n > 5).ToList();

            Console.WriteLine("Ket qua:");
            foreach (var n in result)
            {
                Console.Write(n + " "); 
            }

            Console.ReadLine();
        }
    }
}