namespace CS25_Exception;

class Product
{
  public string Name { set; get; }
  public int Price { set; get; }
  public string Origin { set; get; }
  public int ID { set; get; }
  public string Info()
  {
    return $"Ten: {Name}, Gia: {Price}, Nguon goc: {Origin}, ID: {ID}";
  }

}
class Program
{
    
  static void Main(string[] args)
  {
    // List<Product> products = new List<Product>
    // {
    //   new Product()
    //   {
    //     Name = "Iphone X", Price = 1000, Origin = "China", ID = 1
    //   },
    //   new Product()
    //   {
    //     Name = "Samsung", Price = 1200, Origin = "America", ID = 2
    //   },new Product()
    //   {
    //     Name = "Sony", Price = 1300, Origin = "VietNam", ID = 3
    //   },new Product()
    //   {
    //     Name = "Nokia", Price = 1400, Origin = "ThaiLand", ID = 4
    //   }
    // };
    // foreach (var item in products)
    // {
    //   System.Console.WriteLine(item.Info());
    // }
    // var result = products.FindAll(
    //   p =>
    //   {
    //     return p.Price <= 1200;
    //   }
    // );
    // foreach (var p in result)
    // {
    //   System.Console.WriteLine($"{p.Name} - {p.Price} - {p.Origin} - {p.ID}");
    // }
    // products.Sort(
    //   (p1, p2) =>
    //   {
    //     return p1.Price - p2.Price;
    //   }
    // );
    // foreach (var p in products)
    // {
    //   System.Console.WriteLine($"{p.Name} - {p.Price} - {p.Origin} - {p.ID}");
    // }

    // SortedList<string, Product> products = new SortedList<string, Product>();
    // products["sanPham1"] = new Product()
    // {
    //   Name = "Iphone",
    //   Price = 1000,
    //   Origin = "China"
    // };
    // products["sanPham2"] = new Product()
    // {
    //   Name = "Samsung",
    //   Price = 1200,
    //   Origin = "America"
    // };
    // products["sanPham3"] = new Product()
    // {
    //   Name = "Sony",
    //   Price = 900,
    //   Origin = "VietNam"
    // };
    // products.Add("sanPham4", new Product() 
    // {Name = "Xiaomi",
    //   Price = 800,
    //   Origin = "Dai Loan"
    // });
    // var p = products["sanPham1"];
    // System.Console.WriteLine(p.Name);

    // var keys = products.Keys;
    // var values = products.Values;
    // foreach (var key in keys)
    // {
    //   System.Console.WriteLine(products[key].Name);
    // }
    // foreach (KeyValuePair<string, Product> item in products)
    // {
    //   var key = item.Key;
    //   var value = item.Value;
    //   System.Console.WriteLine($"{key} - {value.Name}");
    // }

    // Queue<string> cacHoSo = new Queue<string>();
    // cacHoSo.Enqueue("Ho so 1");
    // cacHoSo.Enqueue("Ho so 2");
    // cacHoSo.Enqueue("Ho so 3");
    // cacHoSo.Enqueue("Ho so 4");
    // cacHoSo.Enqueue("Ho so 5");

    // var hoSo = cacHoSo.Dequeue();
    // System.Console.WriteLine(hoSo);
    // System.Console.WriteLine(cacHoSo.Count());
    // Stack<string> stack = new Stack<string>();
    // stack.Push("Ho so 1");
    // stack.Push("Ho so 2");
    // stack.Push("Ho so 3");
    // stack.Push("Ho so 4");
    // stack.Push("Ho so 5");
    // var p = stack.Peek();
    // System.Console.WriteLine(p);
    // System.Console.WriteLine(stack.Count());

    // LinkedList<string> linkedList = new LinkedList<string>();
    // Dictionary<string, int> soDem = new Dictionary<string, int>()
    // {
    //   ["one"] = 1,
    //   ["two"] = 2
    // };
    // soDem["three"] = 3;
    // soDem.Add("four", 4);
    // foreach (var item in soDem.Keys)
    // {
    //   var value = soDem[item];
    //   System.Console.WriteLine($"{item} - {value}");
    // }

    HashSet<int> set1 = new HashSet<int>();
    set1.Add(4);
    set1.Add(53);
    set1.Add(1);
    set1.Add(2);
    set1.Add(6);

    HashSet<int> set2 = new HashSet<int>();
    set1.Add(5);
    set1.Add(23);
    set1.Add(15);
    set1.Add(22);
    set1.Add(61);
    set1.UnionWith(set2);
    foreach (var item in set1)
    {
      System.Console.WriteLine(item);
    }
  }
}