class Contractor
{
  public string Name { get; set; }
  public string Number { get; set; }
  public string StartDate { get; set;}

  public Contractor(string name, string number, string startDate)
  {
    Name = name;
    Number = number;
    StartDate = startDate;
  }
}

class Subcontractor : Contractor
{
  // Day is 1 night is 2
  public int Shift { get; set; }
  public double HourlyRate { get; set; }
  public Subcontractor(string name, string number, string startDate, int shift, double hourlyRate) : base(name, number, startDate)
  {
    Shift = shift;
    HourlyRate = hourlyRate;
  }

  public float CalculatePay(int hoursWorked)
  {
    float pay = (float)(HourlyRate * hoursWorked);
    if (Shift == 2) // Night shift
    {
      pay *= 1.03f; // Add 3%
    }
    return pay;
  }
}

class Program
{
  static void Main()
  {
    System.Console.WriteLine("Hello, World!");
  }
}