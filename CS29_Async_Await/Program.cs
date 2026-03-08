namespace CS29_Async_Await;

class Program
{
  static void DoSomeThing(int seconds, string msg)
  {
    Thread.Sleep(1000);

  }
  static void Main(string[] args)
  {
    System.Console.WriteLine("---");
    DoSomeThing(0, "asd");
    System.Console.WriteLine("hello world");
  }
}