namespace CS02;

class VuKhi 
{
  public string _name = "";
  int _doSatThuong;

  public VuKhi() 
  {
    
  }
  
  public VuKhi(string name, int doSatThuong) 
  {
    _doSatThuong = doSatThuong;
    _name = name;
  }

  public string NoiSanXuat { set; get; }

  public int SatThuong 
  {
    set => _doSatThuong = value;
    get => _doSatThuong; 
  } 

  public void ThietLapDoSatThuong(int doSatThuong) 
  {
    _doSatThuong = doSatThuong;
  }

  public void TanCong() 
  {
    Console.Write(_name);
    for (int i = 0; i < _doSatThuong; i++) 
    {
      Console.Write(" * ");
    }
    Console.WriteLine();
  }
}
