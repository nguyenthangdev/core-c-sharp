namespace CS16_Generic;

class Program
{
  static void Swap<T>(ref T x, ref T y)
  {
    T temp = x;
    x = y;
    y = temp;
  }
  class Product<A>
  {
    int ID;

    public void SetID(int _id)
    {
      ID = _id;
    }

    public void PrintInfo()
    {
      System.Console.WriteLine($"ID = {ID}");
    }
  }
  static void Main(string[] args)
  {
    string a = "5";
    string b = "45";
    Console.WriteLine($"a = {a}, b = {b}");
    Swap(ref a, ref b);
    Console.WriteLine($"a = {a}, b = {b}");

    Product<int> product = new Product<int>();
    product.SetID(123);
    product.PrintInfo();
    // System.Console.WriteLine(product);

    List<int> list1 = new List<int>();
    list1.Add(123);
    foreach (var item in list1)
    {
      System.Console.WriteLine(item);
    }
  }
}