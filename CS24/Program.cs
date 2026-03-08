namespace CS24;

class CountNumber
{
  public static int number = 0;
  public static void Info()
  {
    System.Console.WriteLine("So lan truy cap: " + number);
  }

  public void Count()
  {
    number++;
  }
}

class Student
{
  public readonly string name; // Chỉ đọc
  public Student(string _name)
  {
    name = _name;
  }
}

class Vector
{
  double x;
  double y;

  public Vector(double _x, double _y)
  {
    x = _x;
    y = _y;
  }

  public void Info()
  {
    System.Console.WriteLine($"x = {x}, y = {y}");
  }

  // operator là từ kháo mặc định, ko thể đổi
  public static Vector operator+(Vector v1, Vector v2)
  {
    return new Vector(v1.x + v2.x, v1.y + v2.y);
  }

  // Indexer [chiso] 
  public double this[int i]
  {
    set
    {
      switch(i)
      {
        case 0:
          x = value;
        break;
        
        case 1:
          y = value;
        break;

        default:
          throw new Exception("Chi so sai");
      }
    }
    get
    {
      switch(i)
      {
        case 0:
          return x;
        
        case 1:
          return y;

        default:
          throw new Exception("Chi so sai");
      }
    }
  }
}
class Program
{
    
  static void Main(string[] args)
  {
    // CountNumber c1 = new CountNumber();
    // CountNumber c2 = new CountNumber();
    // c1.Count();
    // c2.Count();
    // CountNumber.Info();
    // Student s = new Student("Le Van A");
    // // s.name = "Nguyen Van A"; // error
    // System.Console.WriteLine(s.name);

    Vector v1 = new Vector(2, 3);
    v1[0] = 5;
    v1[1] = 6;
    v1.Info();
    // Vector v2 = new Vector(1, 2);
    // var v3 = v1 + v2;
    // v1.Info();
    // v2.Info();
    // v3.Info();

  }
}