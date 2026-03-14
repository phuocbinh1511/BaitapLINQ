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
            Console.WriteLine("SV:Hà Phước Bình - MSSV: 2415053122203");
            Console.WriteLine("Bài 4: Sắp xếp danh sách giảm dần");
            Console.WriteLine("======================================");

            
            List<int> numbers = new List<int> { 5, 1, 8, 3, 2, 7, 4, 6 };

         
            var descNumbers = numbers.OrderByDescending(n => n).ToList();

            Console.WriteLine("Danh sách sau khi sắp xếp giảm dần:");
            foreach (var n in descNumbers)
            {
                Console.Write(n + " ");
            }
            

            Console.ReadLine();
        }
    }
}