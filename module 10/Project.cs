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
    List<Subcontractor> subcontractors = new List<Subcontractor>(); 
    while (true)
    {
      // Write options
      Console.WriteLine("1. Add a Subcontractor");
      Console.WriteLine("2. Display Subcontractors");
      Console.WriteLine("3. Display Pay for Subcontractors");


      Console.Write("Select an option: ");
      // Read input
      string selection = Console.ReadLine() ?? string.Empty;
      Console.WriteLine();

      switch (selection)
      {
        case "1":
          // Add a Subcontractor
          Console.Write("Enter name: ");
          string name = Console.ReadLine() ?? string.Empty;
          Console.Write("Enter number: ");
          string number = Console.ReadLine() ?? string.Empty;
          Console.Write("Enter start date: ");
          string startDate = Console.ReadLine() ?? string.Empty;
          Console.Write("Enter shift (1 for day, 2 for night): ");
          int shift = int.Parse(Console.ReadLine() ?? "1");
          Console.Write("Enter hourly rate: ");
          double hourlyRate = double.Parse(Console.ReadLine() ?? "0");
          subcontractors.Add(new Subcontractor(name, number, startDate, shift, hourlyRate));
          break;
        case "2":
          // Display Subcontractors
          foreach (var sub in subcontractors)
          {
            Console.WriteLine($"Name: {sub.Name}, Number: {sub.Number}, Start Date: {sub.StartDate}, Shift: {sub.Shift}, Hourly Rate: {sub.HourlyRate}");
          }
          break;
        case "3":
          // Display Pay for Subcontractors
          Console.Write("Enter hours worked: ");
          int hoursWorked = int.Parse(Console.ReadLine() ?? "0");

          foreach (var sub in subcontractors)
          {
            float pay = sub.CalculatePay(hoursWorked);
            Console.WriteLine($"Pay for {sub.Name}: {pay}");
          }
          break;
        default:
          Console.WriteLine("Invalid selection.");
          break;
      }
    }
  }
}