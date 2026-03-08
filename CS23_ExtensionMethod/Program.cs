using MyLib;

namespace CS23_ExtensionMethod;

static class Abc
{
  public static void Print(this string s, ConsoleColor color)
  {
    Console.ForegroundColor = color;
    Console.WriteLine(s);
  }
}
class Program
{
  static void Main(string[] args)
  {
    // int[] mang = [1, 2, 3, 4];
    // int max = mang.Max();
    // System.Console.WriteLine(max);
    // string s = "Xin chao cac ban";
    // s.Print(ConsoleColor.Blue);
    // Print(s, ConsoleColor.Red);
    // Print(s, ConsoleColor.Black);
    double a = 2.0;
    Console.WriteLine(a.BinhPhuong());
    Console.WriteLine(a.CanBacHai());
    Console.WriteLine(a.Sin());

  }
}