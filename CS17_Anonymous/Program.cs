using System.Linq;

namespace CS17_Anonymous;

class Program
{
  class SinhVien
  {
    public string HoTen { set; get; }
    public int NamSinh { set; get; }
    public string NoiSinh { set; get; }
  }

  static void Main(string[] args)
  {
    // var sanPham = new
    // {
    //     Ten = "Iphone 17 promax",
    //     Gia = 1000,
    //     namSX = 2025
    // };
    // // sanPham.Ten = "Iphone 15"; // Error

    // System.Console.WriteLine(sanPham.Ten);
    // System.Console.WriteLine(sanPham.Gia);
    // Anonymous - Kiểu dữ liệu vô danh
    List<SinhVien> cacSinhVien = new List<SinhVien>()
    {
      new SinhVien() { HoTen = "Nam", NamSinh = 2000, NoiSinh = "Ha Noi" },
      new SinhVien() { HoTen = "Long", NamSinh = 2001, NoiSinh = "Hai Phong" },
      new SinhVien() { HoTen = "Huy", NamSinh = 2002, NoiSinh = "Quang Ninh" },
      new SinhVien() { HoTen = "Linh", NamSinh = 2002, NoiSinh = "Thanh Hoa" }
    };

    var ketQua = from sv in cacSinhVien 
                  where sv.NamSinh <= 2001 
                  select new
                  {
                    Ten = sv.HoTen,
                    NS = sv.NoiSinh
                  };
    
    foreach (var item in ketQua)
    {
      System.Console.WriteLine(item.Ten + " - " + item.NS);
    }

    // Dynamic - Kiểu dữ liệu động
  }
}