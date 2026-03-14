using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class SinhVien
{
    public string Ten { get; set; }
    public int Tuoi { get; set; }
    public string Khoa { get; set; }
    public double DiemTB { get; set; }
    public int NamHoc { get; set; }
}

class Program
{
    static void Main()
    {
        Console.WriteLine("SV: Hà Phước Bình - MSSV: 2415053122203");
        List<SinhVien> dsSV = new List<SinhVien>
        {
            new SinhVien { Ten = "An", Tuoi = 19, Khoa = "Công nghệ số", DiemTB = 8.5, NamHoc = 1 },
            new SinhVien { Ten = "Bình", Tuoi = 22, Khoa = "Kinh tế", DiemTB = 7.0, NamHoc = 4 },
            new SinhVien { Ten = "Chi", Tuoi = 18, Khoa = "Công nghệ số", DiemTB = 9.2, NamHoc = 2 },
            new SinhVien { Ten = "Dũng", Tuoi = 21, Khoa = "Ngoại ngữ", DiemTB = 6.5, NamHoc = 3 },
            new SinhVien { Ten = "Giang", Tuoi = 23, Khoa = "Công nghệ số", DiemTB = 8.8, NamHoc = 4 }
        };

        Console.OutputEncoding = System.Text.Encoding.UTF8; 
        Console.WriteLine("=== KẾT QUẢ XỬ LÝ BẰNG LINQ ===\n");

        // 1. Max tuổi và Min tuổi
        var svMaxTuoi = dsSV.OrderByDescending(s => s.Tuoi).FirstOrDefault();
        var svMinTuoi = dsSV.OrderBy(s => s.Tuoi).FirstOrDefault();

        Console.WriteLine($"1. SV lớn tuổi nhất: {svMaxTuoi?.Ten} ({svMaxTuoi?.Tuoi} tuổi)");
        Console.WriteLine($"   SV trẻ tuổi nhất: {svMinTuoi?.Ten} ({svMinTuoi?.Tuoi} tuổi)");

        // 2. Kiểm tra có sinh viên thuộc khoa Công nghệ số hay không
        bool coSV_CNS = dsSV.Any(s => s.Khoa == "Công nghệ số");
        Console.WriteLine($"2. Có SV khoa Công nghệ số không? => {(coSV_CNS ? "Có" : "Không")}");

        // 3. Lấy 1 sinh viên có điểm TB cao nhất khoa (giả sử là khoa Công nghệ số)
        var svDiemCaoNhatCNS = dsSV.Where(s => s.Khoa == "Công nghệ số")
                                   .OrderByDescending(s => s.DiemTB)
                                   .FirstOrDefault();

        Console.WriteLine($"3. SV điểm cao nhất khoa CNS: {svDiemCaoNhatCNS?.Ten} ({svDiemCaoNhatCNS?.DiemTB}đ)");

        // 4. Bỏ qua các SV năm cuối (Năm 4), lấy danh sách còn lại
        var dsConLai = dsSV.Where(s => s.NamHoc != 4).ToList();

        Console.WriteLine("4. Danh sách sinh viên còn lại (loại bỏ năm cuối):");
        dsConLai.ForEach(s => Console.WriteLine($"   - {s.Ten} (Năm {s.NamHoc}, Khoa: {s.Khoa})"));

        Console.ReadLine();
    }
}