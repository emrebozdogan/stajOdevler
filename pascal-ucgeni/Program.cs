using pascal_ucgeni;

while (true)
{
  Console.WriteLine("Enter number of row for pascal triangle:");
  string? row = Console.ReadLine();

  if (row != null)
  {
    if (int.TryParse(row, out int rowInt))
    {
      if (rowInt <= 0)
      {
        Console.WriteLine("Row input needs to be greater then zero! Try again");
      }
      else
      {
        PascalTriangle.Make(rowInt);
        break;
      }
    }
    else
    {
      Console.WriteLine("Please enter valid number instead of text:");
    }
  }
}