namespace CS19;

// abstract class Product
//   {
//     protected double Price { set; get; }

//     public abstract void ProductInfo();

//     public void Test() => ProductInfo();
//   }

// class Iphone : Product
// {
//   public Iphone() => Price = 500;
//   public override void ProductInfo()
//   {
//     System.Console.WriteLine("Ghi de");
//     System.Console.WriteLine($"Gia san pham {Price}");
//   }
// }
interface IHinhHoc
{
  public double TinhChuVi();
  public double TinhDienTich();
}

class HinhChuNhat : IHinhHoc
{
  public double _a;
  public double _b;
  public HinhChuNhat(double a, double b)
  {
    _a = a;
    _b = b;
  }

  public double A { set; get; }

  public double B { set; get; }

  public double TinhChuVi()
  {
    return 2 * (_a + _b);
  }

  public double TinhDienTich()
  {
    return _a * _b;
  }
}

class HinhTron : IHinhHoc
{
  public double _r;

  public HinhTron(double r)
  {
    _r = r;
  }

  public double TinhChuVi()
  {
    return 2 * _r * Math.PI;
  }

  public double TinhDienTich()
  {
    return Math.PI * _r * _r;
  }
}
class Program
{
  
  static void Main(string[] args)
  {
    // Iphone iphone = new Iphone();
    // iphone.Test();
    IHinhHoc h = new HinhChuNhat(4, 5);
    Console.WriteLine($"Dien tich: {h.TinhDienTich()}, Chu vi: {h.TinhChuVi()}");
    IHinhHoc t = new HinhTron(1);
    Console.WriteLine($"Dien tich: {t.TinhDienTich()}, Chu vi: {t.TinhChuVi()}");

  }
}