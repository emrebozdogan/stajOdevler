namespace hafizaKartOyunu;

public static class InputHelper
{
  public static int GetValidNumber(string message)
  {
    Console.WriteLine(message);
    while (true)
    {
      String? input = Console.ReadLine();
      if (input != null)
      {
        if (int.TryParse(input, out int number))
        {
          if (number <= 16 && number > 0)
          {
            return number;
          }
          else
          {
            Console.WriteLine("Lutfen gecerli bir kart seciniz >>");
          }
        }
        else
        {
          Console.WriteLine("Lutfen gecerli bir kart seciniz >>");
        }
      }
    }
  }
}