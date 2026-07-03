namespace basit_hesap_makinesi;

public static class InputHelper
{
  public static string GetMenuInput(string message, params string[] validOptions)
  {
    while (true)
    {
      Console.WriteLine(message);
      string? input = Console.ReadLine();

      if (input != null)
      {
        if (validOptions.Contains(input))
        {
          return input;
        }
        else
        {
          Console.WriteLine("Please select from available options:");
        }
      }
      else
      {
        Console.WriteLine("Input cannot be empty!:");
      }
    }
  }

  public static double GetOperationValue(string message)
  {
    while (true)
    {
      Console.WriteLine(message);
      string? input = Console.ReadLine();

      if (input != null)
      {
        if (double.TryParse(input, out double result))
        {
          return result;
        }
        else
        {
          Console.WriteLine("Please enter a valid number:");
        }
      }
      else
      {
        Console.WriteLine("Input cannot be empty!:");
      }
    }
  }
}
