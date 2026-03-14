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
            Console.WriteLine("Bai 16: Tinh tong cac phan tu (Sum)");
            Console.WriteLine("======================================");

            List<int> numbers = new List<int> { 1, 5, 10, 20, 14 };

            int tong = numbers.Sum();

            Console.WriteLine("Danh sach: 1, 5, 10, 20, 14");
            Console.WriteLine("Tong cac phan tu trong danh sach la: " + tong);

            Console.ReadLine();
        }
    }
}