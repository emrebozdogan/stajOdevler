namespace SinavNotuHesaplama;

public static class InputHelper
{
  public static string GetStringOption(string message)
  {
    Console.WriteLine(message);
    while (true)
    {
      string? input = Console.ReadLine();

      if (input != null)
      {
        return input;
      }
      else
      {
        Console.WriteLine("Enter valid input!");
      }
    }
  }

  public static string GetStringMenuOption(string message)
  {
    Console.WriteLine(message);
    while (true)
    {
      string? input = Console.ReadLine();

      if (input != null)
      {
        switch (input.ToLower())
        {
          case "h":
            return input;

          case "e":
            return input;

          default:
            Console.WriteLine("Enter only available options!");
            break;
        }
        return input;
      }
      else
      {
        Console.WriteLine("Enter valid input!");
      }
    }
  }

  public static int GetValidIntOption(string message)
  {
    Console.WriteLine(message);
    while (true)
    {
      string? input = Console.ReadLine();

      if (input != null)
      {
        if (int.TryParse(input, out int result))
        {
          if (result < 0)
          {
            Console.WriteLine("Number cannot be negative!!");
          }
          else
          {
            return result;
          }
        }
        else
        {
          Console.WriteLine("Please enter valid integer value!");
        }
      }
      else
      {
        Console.WriteLine("Please enter valid integer value!");
      }
    }
  }

  public static int GetValidPercentageOption(string message, int gradeNumber, double totalPercentage)
  {
    Console.WriteLine(message);
    while (true)
    {
      string? input = Console.ReadLine();

      if (input != null)
      {
        if (int.TryParse(input, out int result))
        {
          if (result > 100)
          {
            Console.WriteLine($"Grade percentage cannot be bigger than 100\nEnter percentage of {gradeNumber}. grade. Remaining percentage is {totalPercentage} >>");
          }
          else if (result < 0)
          {
            Console.WriteLine($"Grade percentage cannot be less than 0\n\nEnter percentage of {gradeNumber}. grade. Remaining percentage is {totalPercentage} >>");
          }
          else
          {
            return result;
          }
        }
        else
        {
          Console.WriteLine($"Please enter valid integer value!\nEnter percentage of {gradeNumber}. grade. Remaining percentage is {totalPercentage} >>");
        }
      }
      else
      {
        Console.WriteLine($"Please enter valid integer value!\nEnter percentage of {gradeNumber}. grade. Remaining percentage is {totalPercentage} >>");
      }
    }
  }

  public static int GetValidGradeOption(string message, int gradeNumber)
  {
    Console.WriteLine(message);
    while (true)
    {
      string? input = Console.ReadLine();

      if (input != null)
      {
        if (int.TryParse(input, out int result))
        {
          if (result > 100)
          {
            Console.WriteLine($"Grade cannot be bigger than 100\nEnter {gradeNumber}. grade >>");
          }
          else if (result < 0)
          {
            Console.WriteLine($"Grade cannot be less than 0\nEnter {gradeNumber}. grade >>");
          }
          else
          {
            return result;
          }
        }
        else
        {
          Console.WriteLine($"Please enter valid integer value!\nEnter {gradeNumber}. grade >>");
        }
      }
      else
      {
        Console.WriteLine($"Please enter valid integer value!\nEnter {gradeNumber}. grade >>");
      }
    }
  }
}
