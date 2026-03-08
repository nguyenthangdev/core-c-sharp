namespace CS20_Delegate;

// delegate (Type) bien = phuongthuc
class Program
{
  public delegate void ShowLog(string message);

  static void Info(string s)
  {
    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine(s);
    Console.ResetColor();
  }

  // delegate int KIEU1();
  // static int Tong(int a, int b) => a + b;
  // static int Hieu(int a, int b) => a - b;
  static void Tong(int a, int b, ShowLog c)
  {
    int kq = a + b;
    c?.Invoke($"Tong la: {kq}");
  }
  static void Main(string[] args)
  {
    // ShowLog log = null;
    // log = Info;
    // log += Info;
    // log("Xin chao");
    // log?.Invoke("Xin chao Abc");
    // Action, Func - delegate (generic)
    // Action action;                // delegate void KIEU();
    // Action<string, int> action1;  // delegate void KIEU(string a, int b);
    // Action<string> action2;
    // action2 = Info;
    // action2?.Invoke("Action2 day");

    // KIEU1 f1;
    // Func<int> f1; // ~ delegate int KIEU1();
    // Func<string, double, string> f2; // ~ delegate string KIEU2(string a, double b);

    // Func<int, int, int> tinhToan; // ~ delegate int KIEU(int a, int b);
    // int a = 5;
    // int b = 10;
    // tinhToan = Tong;
    // System.Console.WriteLine($"Tong la: {tinhToan(a, b)}");
    Tong(4, 5, Info);
  }
}