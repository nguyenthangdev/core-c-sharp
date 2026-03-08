namespace CS02;

class Student : IDisposable 
{
  public string _name = "";
  public Student(string name) 
  {
    _name = name;
    Console.WriteLine("Khoi tao " + name);
  }
  ~Student() 
  {
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Huy " + _name);
    Console.ResetColor();
  }

    public void Dispose() 
    {
      Console.ForegroundColor = ConsoleColor.Red;
      Console.WriteLine("Huy (Disposable) " + _name);
      Console.ResetColor();
    }
}

class Program 
{
  public static void Main(string[] args) 
  {
    // Console.WriteLine("Hello World Thangdz!");
    // Console.WriteLine("Hello ban nha");
    // const string a = "456";
    // int b = 123;
    // char c = '1';
    // bool d = true;
    // Object e;
    // e = a;
    // Console.WriteLine(a);
    // Console.WriteLine(b);
    // Console.WriteLine(c);
    // Console.WriteLine(d);
    // bool g = 2 != 3;

    // for (int i = 0; i < 10; i++) {
    //     Console.WriteLine(i);
    // }
    // string[] k = new string[3];
    // k[0] = "Le Van A";
    // k[1] = "Le Van B";
    // k[2] = "Le Van C";
    // Console.WriteLine();
    // int[] numbers = [1, 2, 3, 4, 5];
    // Console.WriteLine(numbers);
    // Console.WriteLine(numbers.Sum());
    // foreach (var item in numbers) {   
    //     Console.WriteLine(item);
    // }
    // for (int i = 0; i < k.Length; i++) {
    //     Console.WriteLine(k[i]);
    // }
    // Console.WriteLine("So sanh 2 va 3: " + g);

    // int[,] test = new int[2, 3] {{1, 2, 3}, {2, 3, 4}};
    // for (int i = 0; i < 2; i++) {
    //     for (int j = 0; j < 3; j++) {
    //         Console.Write(test[i, j] + " ");
    //     }
    //     Console.WriteLine();
    // }
    // int a = 5;
    // Binhphuong(ref a);
    // Console.WriteLine(a);
    VuKhi sungLuc = new VuKhi();
    VuKhi sungMay = new VuKhi("Sung May", 15);
    
    sungLuc._name = "Sung luc";
    sungLuc.ThietLapDoSatThuong(5);

    Console.WriteLine(sungLuc.SatThuong);

    sungLuc.NoiSanXuat = "My";
    Console.WriteLine(sungLuc.NoiSanXuat);
    
    sungLuc.TanCong();
    sungMay.TanCong();

    // for (int i = 0; i < 100; i++) 
    // {
    //   Student student = new Student("Sinh vien " + i);
    //   student = null;
    // }
    using (Student s = new Student("Ten sinh vien: "))
    {
      
    }
    
  }
  // static void Binhphuong(ref int x) {
  //   x *= x;
  //   Console.WriteLine(x);
  // }
}
