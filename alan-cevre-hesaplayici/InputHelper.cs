namespace alan_cevre_hesaplayici;

public static class InputHelper
{
  public static double GetValidDouble(string message)
  {
    Console.WriteLine(message);
    while (true)
    {
      String? input = Console.ReadLine();
      if (input != null)
      {
        if (double.TryParse(input, out double result))
        {
          if (result > 0)
          {
            return result;
          }
          else
          {
            Console.WriteLine("Length cannot be negative number! Please enter a positive number:");
          }
        }
        else
        {
          Console.WriteLine("Wrong input! Please enter a valid number instead of text:");
        }
      }
    }
  }

  public static string GetValidMenuOption(string message, params string[] validOptions)
  {
    Console.WriteLine(message);
    while (true)
    {
      String? input = Console.ReadLine();
      if (input != null)
      {
        if (validOptions.Contains(input))
        {
          return input;
        }
        else
        {
          Console.WriteLine("Wrong input! Please enter the options available:");
        }
      }
    }
  }
}