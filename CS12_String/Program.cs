using System.Text;

namespace CS12_String;
class Program
{
  static void Main(string[] args)
  {
    // string loiChao; // null
    // // System.Console.WriteLine(loiChao);
    // string ten = "ThangNguyen";
    // loiChao = "Xin chao!";

    // string thongBao = loiChao + " " + ten;
    // thongBao += "!";
    // System.Console.WriteLine(thongBao);
    // string test = "toi la Thang";
    // string[] result = test.Split();
    // foreach (var item in result)
    // {
    //   Console.WriteLine(item);
    // }
    // int[] arr = [1, 2, 3];
    // int[] arr1 = {1, 2, 3};
    // foreach (var item in arr1)
    // {
    //   System.Console.WriteLine(item);
    // }
    // string[] chuoiCon = ["Hoc", "lap", "trinh", "C#"];
    // string result = string.Join('.', chuoiCon);
    // System.Console.WriteLine(result);
    StringBuilder thongBao = new StringBuilder();
    thongBao.Append("Xin");
    thongBao.Append(" chao cac ban!");
    thongBao.Replace("Xin", "Chao mung");

    string kq = thongBao.ToString();
    System.Console.WriteLine(thongBao);
    System.Console.WriteLine(kq);

  }
}