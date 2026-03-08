using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace CS32_Type_Attribute;

class Program
{
  class User
  {
    [Required(ErrorMessage = "Name phai thiet lap")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Ten phai dai tu 3 den 100 ky tu")]
    public string Name { get; set; }

    [Range(18, 80, ErrorMessage = "Ten phai tu 18 den 80 ")]
    public int Age { get; set; }

    [Phone]
    public string PhoneNumber { get; set; }

    [EmailAddress(ErrorMessage = "Dia chi email sai cau truc")]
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
      Name = null,
      Age = 100,
      PhoneNumber = "0192102112",
      Email = "nv@gmail.com"
    };
    
    ValidationContext context = new ValidationContext(user);

    var result = new List<ValidationResult>();

    // true: kiem tra tat ca thuoc tinh
    bool kq = Validator.TryValidateObject(user, context, result, true);
    if (!kq)
    {
      result.ToList().ForEach((er) =>
      {
        System.Console.WriteLine(er.MemberNames.First());
        System.Console.WriteLine(er.ErrorMessage);
      });
    }
  }
}