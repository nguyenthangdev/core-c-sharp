using System.Reflection;

namespace CS32_Type_Attribute;

class Program
{
  // Type -> class, struct, ..., int, bool,...
  // Attribute
  // Reflection: Thông tin kiểu dữ liệu, thời điểm thực thi
  // AtributeName

  // [AtributeName(thamso)]

  [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method | AttributeTargets.Property)]
  class MoTaAttribute : Attribute
  {
    public string ThongTinChiTiet { get; set; }
    public MoTaAttribute(string _ThongTinChiTiet)
    {
      ThongTinChiTiet = _ThongTinChiTiet;
    }
  }

  [MoTa("Lop chua thong tin ve user tren he thong")]
  class User
  {
    [MoTa("Ten nguoi dung")]
    public string Name { get; set; }

    [MoTa("Tuoi")]
    public int Age { get; set; }

    [MoTa("Sdt ca nhan")]
    public string PhoneNumber { get; set; }

    [MoTa("Email ca nhan")]
    public string Email { get; set; }
  }
  static void Main(string[] args)
  {
    // int a = 1;
    // Type t1 = typeof(int);
    // var t2 = typeof(string);
    // var t3 = typeof(Array);

    // var t = a.GetType();
    // System.Console.WriteLine(t.FullName);
    User user = new User()
    {
      Name = "ThangNguyen",
      Age = 20,
      PhoneNumber = "0192102112",
      Email = "nv@gmail.com"
    };
    var properties = user.GetType().GetProperties();

    foreach (PropertyInfo property in properties)
    {
      foreach (var attr in property.GetCustomAttributes(false))
      {
        MoTaAttribute mota = attr as MoTaAttribute;
        if (mota != null)
        {
          var value = property.GetValue(user);
          var name = property.Name;
          System.Console.WriteLine($"({name}) - {mota.ThongTinChiTiet}: {value}");
        }
      }
    }
  }
}