namespace CS22_Event;

public delegate void SuKienNhapSo(int x);

// publisher
class DuLieuNhap : EventArgs
{
  public int data { set; get; }

  public DuLieuNhap(int x) => data = x;
}
class UserInput
  {
    // public event SuKienNhapSo suKienNhapSo;
    public event EventHandler suKienNhapSo; // ~ delegate void KIEU(object? sender, EventArgs args);

    public void Input()
    {
        do
        {
          System.Console.WriteLine("Nhap vao so nguyen: ");
          string s = Console.ReadLine();
          int i = Int32.Parse(s);
          // phát sự kiện
          // suKienNhapSo?.Invoke(i);
          suKienNhapSo?.Invoke(this, new DuLieuNhap(i));
        } while (true);
        
    }
  }

class TinhCan
{
  public void Sub(UserInput input)
  {
    // + là nhận sự kiện
    input.suKienNhapSo += Can;
  }
  // public void Can(int i)
  // {
  //   System.Console.WriteLine($"Can bac 2 cua so {i} la {Math.Sqrt(i)}");
  // }

  // ~ delegate void KIEU(object? sender, EventArgs args);
  public void Can(object sender, EventArgs e)
  {
    DuLieuNhap duLieuNhap = (DuLieuNhap)e;
    int i = duLieuNhap.data;
    System.Console.WriteLine($"Can bac 2 cua so {i} la {Math.Sqrt(i)}");
  }
}

class BinhPhuong
{
  public void Sub(UserInput input)
  {
    // + là nhận sự kiện
    input.suKienNhapSo += TinhBinhPhuong;
  }
  // public void TinhBinhPhuong(int i)
  // {
  //   System.Console.WriteLine($"Binh phuong cua so {i} la {i * i}");
  // }

  // ~ delegate void KIEU(object? sender, EventArgs args);
  public void TinhBinhPhuong(object sender, EventArgs e)
  {
    DuLieuNhap duLieuNhap = (DuLieuNhap)e;
    int i = duLieuNhap.data;
    System.Console.WriteLine($"Binh phuong cua so {i} la {i * i}");
  }
}
class Program
{
  /*
    publisher -> class - phát sự kiện
    subcriber -> class - nhận sự kiện
  */

  static void Main(string[] args)
  {
    // publisher
    UserInput userInput = new UserInput();
    userInput.suKienNhapSo += (sender, e) =>
    {
      DuLieuNhap duLieuNhap = (DuLieuNhap)e;
      System.Console.WriteLine("Ban vua nhap so: " + duLieuNhap.data);
    };
    // subcriber
    TinhCan tinhCan = new TinhCan();
    tinhCan.Sub(userInput);

    BinhPhuong binhPhuong = new BinhPhuong();
    binhPhuong.Sub(userInput);
    userInput.Input();
  }
}