namespace CS31_UsePackage;
using Newtonsoft.Json;
using XTLAB.Utils;

class Program
{

  class Product
  {
    public string Name { set; get; }
    public DateTime Expiry { set; get; }
    public string[] Sizes { set; get; }
  }
  // /home/thang/Documents/web-programming/courses/dotnet/CS31_UsePackage/CS31_UsePackage.csproj
  // /home/thang/Documents/web-programming/courses/dotnet/Utils/Utils.csproj
  static void Main(string[] args)
  {
    // Product product = new Product();
    // product.Name = "Apple";
    // product.Expiry = new DateTime(2008, 12, 28);
    // product.Sizes = new string[] { "Small" };

    // string json = JsonConvert.SerializeObject(product);
    // System.Console.WriteLine(json);
    // {
    //   "Name": "Apple",
    //   "Expiry": "2008-12-28T00:00:00",
    //   "Sizes": [
    //     "Small"
    //   ]
    // }
    // string json = @"{
    //   ""Name"": ""Apple"",
    //   ""Expiry"": ""2008-12-28T00:00:00"",
    //   ""Sizes"": [""Small""]
    // }";

    // var product = JsonConvert.DeserializeObject<Product>(json);

    // System.Console.WriteLine(product.Name);
    double a = 3432;
    var kq = ConvertMoneyToText.NumberToText(a);
    System.Console.WriteLine(kq);
    ConvertMoneyToText.Hello();
  }
}