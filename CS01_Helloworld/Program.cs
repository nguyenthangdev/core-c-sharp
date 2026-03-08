namespace CS01_Helloworld;
class Program {
  public static void Main(string[] args) 
  {
    ///
    Console.WriteLine("Hello World Thangdz!");
    Console.WriteLine("Hello ban nha");
    Console.WriteLine(Tong(1, 2));
  }
  
  /// <summary>
  /// Phuong thuc tra ve tong 2 so nguyen
  /// </summary>
  /// <param name="a">So nguyen 1</param>
  /// <param name="b">So nguyen 2</param>
  /// <returns>Tong a + b</returns>
  static int Tong(int a, int b) 
  {
    return (a + b); 
  }
}  
