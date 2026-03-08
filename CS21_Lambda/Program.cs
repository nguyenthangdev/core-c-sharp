namespace CS21_Lambda;

// delegate (Type) bien = phuongthuc
class Program
{
  /*
  Lambda - Anonymous function

  1)
  (tham_so) => bieu_thuc;

  2) 
  (tham_so) => {
    cac bieu thuc;
    return bieu_thuc_tra_ve;
  }
  */
  static void Main(string[] args)
  {
    // Action<string> thongBao;
    // thongBao = (string s) => System.Console.WriteLine(s); // ~ delegate void KIEU(string s); = Action<string>
    // thongBao?.Invoke("Xin chao");
    // Action<string, string> welcome;
    // welcome = (string a, string b) => System.Console.WriteLine(a + " " + b); // ~ delegate void KIEU(string s); = Action<string>
    // welcome?.Invoke("Xin chao", "ban");
    // Action<string, string> welcome;
    // welcome = (a, b) => System.Console.WriteLine(a + " " + b); // ~ delegate void KIEU(string s); = Action<string>
    // welcome?.Invoke("Xin chao", "ban");
    // Action<string, string> welcome;
    // welcome = (a, b) =>
    // {
    //   Console.ForegroundColor = ConsoleColor.Blue;
    //   System.Console.WriteLine(a + " " + b);
    //   Console.ResetColor();
    // };
    // welcome?.Invoke("Xin chao", "ban");
    // welcome?.Invoke("Chao mung", "ban");

    // Func<int, int, int> tinhToan;
    // tinhToan = (a, b) =>
    // {
    //   int kq = a + b;
    //   return kq;
    // };
    // System.Console.WriteLine(tinhToan?.Invoke(5, 6));
    int[] mang = [1, 2, 3, 4, 5, 6];
    var kq = mang.Select(
      x => {
        return Math.Sqrt(x);
      }
    );
    foreach (var item in kq)
    {
      System.Console.WriteLine(item);
    }


    // (int a, int b) =>
    // {
    //   int kq = a + b;
    //   return kq;
    // };
  }
}